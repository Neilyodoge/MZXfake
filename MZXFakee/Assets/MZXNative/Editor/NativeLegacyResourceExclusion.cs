using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MZX.Native.EditorPort
{
    // Full Player only: keep legacy prefab GUID references, remove their Resources lookup roots.
    // A journal is persisted BEFORE any move so interrupted builds can be recovered explicitly.
    public static class NativeLegacyResourceExclusion
    {
        static readonly string[] AllowedRoots = {
            "Assets/OriginalArt/Resources", "Assets/OriginalUI/Dependencies/Resources"
        };
        const string Suffix = "__MZXFullPlayerExcluded";
        const string JournalName = "native-full-player-resource-directory-exclusions.json";
        [Serializable] public sealed class Folder { public string source, destination, guid, state; }
        [Serializable] public sealed class Transaction {
            public int version = 1;
            public string project, state, started, updated;
            public Folder[] folders;
        }
        [Serializable] sealed class Collision { public string[] paths; }
        [Serializable] sealed class CollisionReport { public Collision[] nativeCollisions; }

        static string Project => Path.GetFullPath(Path.Combine(Application.dataPath, "..")).TrimEnd('\\', '/');
        static string Journal => Path.Combine(Project, "Research/FullGamePort", JournalName);
        static bool Exists(string path) => Directory.Exists(path) || File.Exists(path);
        static void NoReparsePoints(string path)
        {
            for (var info = new DirectoryInfo(path); info != null; info = info.Parent)
                if (info.Exists && (info.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Resource exclusion refuses a reparse point: " + info.FullName);
        }
        static string Absolute(string assetPath)
        {
            if (!AllowedRoots.Any(root => assetPath == root || assetPath == root + Suffix))
                throw new InvalidDataException("Unexpected legacy resource directory: " + assetPath);
            var absolute = Path.GetFullPath(Path.Combine(Project, assetPath));
            var assets = Path.GetFullPath(Application.dataPath).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            if (!absolute.StartsWith(assets, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Resource exclusion path escaped this project's Assets directory.");
            NoReparsePoints(absolute);
            return absolute;
        }
        static void Validate(Transaction transaction)
        {
            if (transaction == null || transaction.version != 1 ||
                !string.Equals(transaction.project, Project, StringComparison.OrdinalIgnoreCase) ||
                transaction.folders == null || transaction.folders.Length == 0 ||
                transaction.folders.Length > AllowedRoots.Length)
                throw new InvalidDataException("Resource exclusion journal does not match this project.");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var folder in transaction.folders) {
                if (folder == null || !AllowedRoots.Contains(folder.source) ||
                    folder.destination != folder.source + Suffix || !seen.Add(folder.source) ||
                    !Guid.TryParseExact(folder.guid, "N", out _))
                    throw new InvalidDataException("Resource exclusion journal has an invalid folder entry.");
                Absolute(folder.source); Absolute(folder.destination);
            }
        }
        static void Save(Transaction transaction)
        {
            Validate(transaction);
            transaction.updated = DateTime.UtcNow.ToString("o");
            Directory.CreateDirectory(Path.GetDirectoryName(Journal));
            var temporary = Journal + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(transaction, true));
            if (File.Exists(Journal)) File.Replace(temporary, Journal, null);
            else File.Move(temporary, Journal);
        }
        static void RequireGuid(string path, string expected)
        {
            if (!AssetDatabase.IsValidFolder(path) || AssetDatabase.AssetPathToGUID(path) != expected)
                throw new IOException("Legacy resource folder identity changed: " + path);
        }
        static void Move(string source, string destination, string guid)
        {
            var sourceAbsolute = Absolute(source);
            var destinationAbsolute = Absolute(destination);
            if (!Directory.Exists(sourceAbsolute) || Exists(destinationAbsolute) || Exists(destinationAbsolute + ".meta"))
                throw new IOException("Resource move would overwrite or lose a directory: " + source + " -> " + destination);
            RequireGuid(source, guid);
            var error = AssetDatabase.ValidateMoveAsset(source, destination);
            if (!string.IsNullOrEmpty(error)) throw new IOException(error);
            error = AssetDatabase.MoveAsset(source, destination);
            if (!string.IsNullOrEmpty(error)) throw new IOException(error);
            RequireGuid(destination, guid);
            if (Exists(sourceAbsolute) || Exists(sourceAbsolute + ".meta"))
                throw new IOException("Source remains after legacy resource move: " + source);
        }
        public static string RecoverInterrupted()
        {
            if (!File.Exists(Journal)) return "No legacy resource exclusion journal needs recovery.";
            var transaction = JsonUtility.FromJson<Transaction>(File.ReadAllText(Journal));
            Restore(transaction);
            return "Legacy Resources directories restored with their original GUIDs.";
        }
        public static Transaction Begin()
        {
            // Never start a second exclusion while a previous build may have left roots renamed.
            RecoverInterrupted();
            var audit = JsonUtility.FromJson<CollisionReport>(File.ReadAllText(
                Path.Combine(Project, "Research/FullGamePort/native-resource-name-collision-audit.json")));
            if (audit == null || audit.nativeCollisions == null)
                throw new InvalidDataException("The native Resources collision audit is absent or invalid.");
            var roots = new HashSet<string>(StringComparer.Ordinal);
            foreach (var collision in audit.nativeCollisions) {
                if (collision == null || collision.paths == null)
                    throw new InvalidDataException("Malformed Resources collision audit entry.");
                foreach (var path in collision.paths) {
                    if (path != null && path.StartsWith("Assets/MZXNative/", StringComparison.Ordinal)) continue;
                    var root = AllowedRoots.SingleOrDefault(r => path != null && path.StartsWith(r + "/", StringComparison.Ordinal));
                    if (root == null) throw new InvalidDataException("Unapproved legacy Resources root in audit: " + path);
                    roots.Add(root);
                }
            }
            if (roots.Count == 0) throw new InvalidDataException("The collision audit contains no approved legacy Resources roots.");
            AssetDatabase.SaveAssets();
            var transaction = new Transaction {
                project = Project, state = "planned", started = DateTime.UtcNow.ToString("o"),
                folders = AllowedRoots.Where(roots.Contains).Select(root => new Folder {
                    source = root, destination = root + Suffix,
                    guid = AssetDatabase.AssetPathToGUID(root), state = "planned"
                }).ToArray()
            };
            Validate(transaction);
            foreach (var folder in transaction.folders) {
                RequireGuid(folder.source, folder.guid);
                var destination = Absolute(folder.destination);
                if (Exists(destination) || Exists(destination + ".meta"))
                    throw new IOException("Resource exclusion destination already exists: " + destination);
                // A nested Resources directory would remain globally loadable after the parent rename.
                if (Directory.EnumerateDirectories(Absolute(folder.source), "Resources", SearchOption.AllDirectories).Any())
                    throw new IOException("Nested Resources directory requires an explicit exclusion plan: " + folder.source);
            }
            Save(transaction);
            try {
                foreach (var folder in transaction.folders) {
                    folder.state = "moving"; Save(transaction);
                    Move(folder.source, folder.destination, folder.guid);
                    folder.state = "excluded"; Save(transaction);
                }
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                transaction.state = "excluded"; Save(transaction);
                return transaction;
            }
            catch (Exception original) {
                try { Restore(transaction); }
                catch (Exception recovery) { throw new AggregateException("Legacy resource exclusion failed; journal retained for recovery.", original, recovery); }
                throw;
            }
        }
        public static void Restore(Transaction transaction)
        {
            Validate(transaction);
            transaction.state = "restoring"; Save(transaction);
            var errors = new List<Exception>();
            foreach (var folder in transaction.folders.Reverse()) {
                try {
                    var sourceExists = Exists(Absolute(folder.source));
                    var destinationExists = Exists(Absolute(folder.destination));
                    if (sourceExists == destinationExists)
                        throw new IOException("Cannot safely recover legacy Resources: both directories exist or both are absent: " + folder.source);
                    if (destinationExists) {
                        folder.state = "restoring"; Save(transaction);
                        Move(folder.destination, folder.source, folder.guid);
                    }
                    RequireGuid(folder.source, folder.guid);
                    if (Exists(Absolute(folder.destination) + ".meta"))
                        throw new IOException("Unexpected destination metadata remains: " + folder.destination);
                    folder.state = "restored"; Save(transaction);
                }
                catch (Exception error) { errors.Add(error); }
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            transaction.state = errors.Count == 0 ? "restored" : "recovery-required";
            Save(transaction);
            if (errors.Count > 0) throw new AggregateException("Legacy Resources recovery needs attention; no destination was overwritten.", errors);
        }
    }
}
