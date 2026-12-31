using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.UI;

namespace MZXFake.UI
{
[RequireComponent(typeof(CanvasRenderer))]
public sealed class OriginalNumberLabel : MaskableGraphic
{
	[SerializeField]
	private TMP_FontAsset _font;

	[SerializeField]
	private float _fontSize = 21f;

	[SerializeField]
	private Color _outlineColor = new Color(0f, 0f, 0f, 1f);

	[SerializeField]
	private int _alignment;

	[SerializeField]
	private float _characterSpacing;

	private string _text = string.Empty;

	private char[] _chars = new char[8];

	private int _charCount;

	private bool _fontCacheValid;

	private Dictionary<uint, TMP_Character> _cachedLookup;

	private Texture _cachedAtlas;

	private float _cachedPadding;

	private float _cachedInvAtlasW;

	private float _cachedInvAtlasH;

	private float _cachedCapLine;

	private float _cachedPointSize;

	private bool _fontIsDynamic;

	private bool _scaleCacheValid;

	private float _cachedScale = 1f;

	private float _cachedPadScale;

	private float _cachedYCenter;

	private float _cachedCharWidth;

	private bool _widthCacheValid;

	private float _cachedWidth;

	public TMP_FontAsset Font
	{
		get
		{
			return _font;
		}
		set
		{
			if (!(_font == value))
			{
				_font = value;
				_fontCacheValid = false;
				_scaleCacheValid = false;
				_widthCacheValid = false;
				SetVerticesDirty();
				SetMaterialDirty();
			}
		}
	}

	public float FontSize
	{
		get
		{
			return _fontSize;
		}
		set
		{
			if (_fontSize != value)
			{
				_fontSize = value;
				_scaleCacheValid = false;
				_widthCacheValid = false;
				SetVerticesDirty();
			}
		}
	}

	public string Text
	{
		get
		{
			if (_text == null)
			{
				_text = new string(_chars, 0, _charCount);
			}
			return _text;
		}
		set
		{
			string text = value ?? string.Empty;
			if (!(_text == text))
			{
				_text = text;
				EnsureCharCapacity(text.Length);
				for (int i = 0; i < text.Length; i++)
				{
					_chars[i] = text[i];
				}
				_charCount = text.Length;
				_widthCacheValid = false;
				if (_fontIsDynamic && text.Length > 0)
				{
					_font.TryAddCharacters(text);
				}
				SetVerticesDirty();
			}
		}
	}

	public int Length => _charCount;

	public float CharacterSpacing => _characterSpacing;

	public float PreferredWidth
	{
		get
		{
			if (_widthCacheValid)
			{
				return _cachedWidth;
			}
			_cachedWidth = MeasureWidth();
			_widthCacheValid = true;
			return _cachedWidth;
		}
	}

	public float CharacterWidth
	{
		get
		{
			if (_font == null)
			{
				return _fontSize * 0.5f;
			}
			EnsureFontCache();
			if (_cachedLookup == null)
			{
				return _fontSize * 0.5f;
			}
			EnsureScaleCache();
			return _cachedCharWidth;
		}
	}

	public Color OutlineColor
	{
		get
		{
			return _outlineColor;
		}
		set
		{
			if (!(_outlineColor == value))
			{
				_outlineColor = value;
				SetVerticesDirty();
			}
		}
	}

	public override Texture mainTexture
	{
		get
		{
			EnsureFontCache();
			if (_cachedAtlas != null)
			{
				return _cachedAtlas;
			}
			return base.mainTexture;
		}
	}

	private float MeasureWidth()
	{
		if (_charCount == 0 || _font == null)
		{
			return 0f;
		}
		EnsureFontCache();
		if (_cachedLookup == null)
		{
			return 0f;
		}
		EnsureScaleCache();
		float num = 0f;
		for (int i = 0; i < _charCount; i++)
		{
			if (_cachedLookup.TryGetValue(_chars[i], out var value))
			{
				num += value.glyph.metrics.horizontalAdvance * _cachedScale + _characterSpacing;
			}
		}
		return num;
	}

	public void SetText(char[] buffer)
	{
		SetText(buffer, 0, (buffer != null) ? buffer.Length : 0);
	}

	public void SetText(char[] buffer, int start, int length)
	{
		if (buffer == null)
		{
			length = 0;
		}
		if (_charCount != length || !CharsEqual(buffer, start, length))
		{
			EnsureCharCapacity(length);
			for (int i = 0; i < length; i++)
			{
				_chars[i] = buffer[start + i];
			}
			_charCount = length;
			_text = null;
			_widthCacheValid = false;
			SetVerticesDirty();
		}
	}

	private bool CharsEqual(char[] buffer, int start, int length)
	{
		for (int i = 0; i < length; i++)
		{
			if (_chars[i] != buffer[start + i])
			{
				return false;
			}
		}
		return true;
	}

	private void EnsureCharCapacity(int n)
	{
		if (_chars == null || _chars.Length < n)
		{
			int num;
			for (num = ((_chars == null || _chars.Length == 0) ? 8 : _chars.Length); num < n; num *= 2)
			{
			}
			_chars = new char[num];
		}
	}

	private void EnsureFontCache()
	{
		if (!_fontCacheValid && !(_font == null))
		{
			Texture2D atlasTexture = _font.atlasTexture;
			if (!(atlasTexture == null))
			{
				_cachedLookup = _font.characterLookupTable;
				_cachedAtlas = atlasTexture;
				_cachedPadding = _font.atlasPadding;
				_cachedInvAtlasW = 1f / (float)atlasTexture.width;
				_cachedInvAtlasH = 1f / (float)atlasTexture.height;
				_cachedCapLine = _font.faceInfo.capLine;
				_cachedPointSize = _font.faceInfo.pointSize;
				_fontIsDynamic = _font.atlasPopulationMode != AtlasPopulationMode.Static;
				_fontCacheValid = true;
			}
		}
	}

	private void EnsureScaleCache()
	{
		if (!_scaleCacheValid)
		{
			if (!_fontCacheValid)
			{
				EnsureFontCache();
			}
			_cachedScale = ((_cachedPointSize > 0f) ? (_fontSize / _cachedPointSize) : 1f);
			_cachedPadScale = _cachedPadding * _cachedScale;
			_cachedYCenter = (0f - _cachedCapLine) * _cachedScale * 0.5f;
			_cachedCharWidth = ((_cachedLookup != null && _cachedLookup.TryGetValue(48u, out var value)) ? (value.glyph.metrics.horizontalAdvance * _cachedScale) : (_fontSize * 0.5f));
			_scaleCacheValid = true;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		Canvas canvas = base.canvas;
		if (canvas != null)
		{
			canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.Tangent;
		}
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		if (_charCount == 0 || _font == null)
		{
			return;
		}
		EnsureFontCache();
		if (_cachedLookup == null || _cachedAtlas == null)
		{
			return;
		}
		EnsureScaleCache();
		float cachedScale = _cachedScale;
		float cachedPadding = _cachedPadding;
		float cachedPadScale = _cachedPadScale;
		float cachedInvAtlasW = _cachedInvAtlasW;
		float cachedInvAtlasH = _cachedInvAtlasH;
		float cachedYCenter = _cachedYCenter;
		Dictionary<uint, TMP_Character> cachedLookup = _cachedLookup;
		Color32 color = this.color;
		Vector4 tangent = new Vector4(_outlineColor.r, _outlineColor.g, _outlineColor.b, _outlineColor.a);
		float num = 0f;
		int charCount = _charCount;
		for (int i = 0; i < charCount; i++)
		{
			if (cachedLookup.TryGetValue(_chars[i], out var value))
			{
				num += value.glyph.metrics.horizontalAdvance * cachedScale + _characterSpacing;
			}
		}
		_cachedWidth = num;
		_widthCacheValid = true;
		float num2 = _alignment switch
		{
			1 => base.rectTransform.rect.xMin, 
			2 => base.rectTransform.rect.xMax - num, 
			_ => (0f - num) * 0.5f, 
		};
		for (int j = 0; j < charCount; j++)
		{
			if (cachedLookup.TryGetValue(_chars[j], out var value2))
			{
				Glyph glyph = value2.glyph;
				GlyphMetrics metrics = glyph.metrics;
				GlyphRect glyphRect = glyph.glyphRect;
				float num3 = metrics.width * cachedScale + 2f * cachedPadScale;
				float num4 = metrics.height * cachedScale + 2f * cachedPadScale;
				float num5 = num2 + metrics.horizontalBearingX * cachedScale - cachedPadScale;
				float num6 = metrics.horizontalBearingY * cachedScale - metrics.height * cachedScale - cachedPadScale + cachedYCenter;
				float x = ((float)glyphRect.x - cachedPadding) * cachedInvAtlasW;
				float y = ((float)glyphRect.y - cachedPadding) * cachedInvAtlasH;
				float x2 = ((float)(glyphRect.x + glyphRect.width) + cachedPadding) * cachedInvAtlasW;
				float y2 = ((float)(glyphRect.y + glyphRect.height) + cachedPadding) * cachedInvAtlasH;
				int currentVertCount = vh.currentVertCount;
				UIVertex simpleVert = UIVertex.simpleVert;
				simpleVert.color = color;
				simpleVert.tangent = tangent;
				simpleVert.position = new Vector3(num5, num6);
				simpleVert.uv0 = new Vector2(x, y);
				vh.AddVert(simpleVert);
				simpleVert.position = new Vector3(num5 + num3, num6);
				simpleVert.uv0 = new Vector2(x2, y);
				vh.AddVert(simpleVert);
				simpleVert.position = new Vector3(num5 + num3, num6 + num4);
				simpleVert.uv0 = new Vector2(x2, y2);
				vh.AddVert(simpleVert);
				simpleVert.position = new Vector3(num5, num6 + num4);
				simpleVert.uv0 = new Vector2(x, y2);
				vh.AddVert(simpleVert);
				vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
				vh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
				num2 += metrics.horizontalAdvance * cachedScale + _characterSpacing;
			}
		}
	}
}

}
