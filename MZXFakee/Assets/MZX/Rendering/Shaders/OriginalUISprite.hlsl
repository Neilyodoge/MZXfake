
#include "UnityCG.cginc"
#include "UnityUI.cginc"
#if SOFTMASKABLE
#include "Assets/MZXNative/ShaderIncludes/SoftMask/SoftMask.cginc"
#endif
struct appdata { float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; };
struct v2f { float4 vertex:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; float4 local:TEXCOORD1; half4 mask:TEXCOORD2; half4 originalVertexColor:TEXCOORD4; };
sampler2D _MainTex; float4 _MainTex_ST,_MainTex_TexelSize;
half4 _Color,_TextureSampleAdd; float4 _ClipRect; float _UIMaskSoftnessX,_UIMaskSoftnessY,_MZXUITestTime;
v2f vert(appdata v) {
 v2f o;o.local=v.vertex;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color*_Color;o.originalVertexColor=v.color;
 float2 pixelSize=o.vertex.w;pixelSize/=abs(mul((float2x2)UNITY_MATRIX_P,_ScreenParams.xy));
 float4 rect=clamp(_ClipRect,-2e10,2e10);
 o.mask=half4(v.vertex.xy*2-rect.xy-rect.zw,.25/(.25*half2(_UIMaskSoftnessX,_UIMaskSoftnessY)+abs(pixelSize)));return o;
}
half4 ClipUI(half4 c,v2f i) {
 #ifdef UNITY_UI_CLIP_RECT
 half2 mask=saturate((_ClipRect.zw-_ClipRect.xy-abs(i.mask.xy))*i.mask.zw);c.a*=mask.x*mask.y;
 #endif
 #if SOFTMASKABLE
 c.a *= SoftMask(i.vertex, i.local, c.a);
 #endif
 #ifdef UNITY_UI_ALPHACLIP
 clip(c.a-.001);
 #endif
 return c;
}
float UITime(){return _MZXUITestTime>=0?_MZXUITestTime:_Time.y;}
float4 _MZXUISpriteRect;float _MZXUIUseSpriteRect;
float2 LocalUI(float2 uv){return _MZXUIUseSpriteRect>.5?(uv-_MZXUISpriteRect.xy)/max(_MZXUISpriteRect.zw-_MZXUISpriteRect.xy,.00001):uv;}
half4 SampleUI(float2 uv){
 float2 sampleUV=uv;half inside=1;
 if(_MZXUIUseSpriteRect>.5){sampleUV=lerp(_MZXUISpriteRect.xy,_MZXUISpriteRect.zw,uv);inside=step(0,uv.x)*step(uv.x,1)*step(0,uv.y)*step(uv.y,1);}
 return (tex2D(_MainTex,sampleUV)+_TextureSampleAdd)*inside;
}

float _MZXUI_GLOW;
float _MZXUI_DISTORT;
float _MZXUI_ALPHAROUND;
float _MZXUI_OVERLAY;
float _MZXUI_OVERLAYMULT;
float _MZXUI_FADE;
float _MZXUI_TEXTURESCROLL;
float _MZXUI_ZOOMUV;
float _MZXUI_SHINE;
float _MZXUI_HSV;
float _MZXUI_CLIPPING;
float _MZXUI_GRADIENT2COL;
float _MZXUI_GRADIENT;
float _MZXUI_BLUR;
float _MZXUI_ALPHACUTOFF;
float _MZXUI_CONTRAST;
float _MZXUI_ROUNDWAVEUV;
float _MZXUI_OFFSETUV;
float _MZXUI_GREYSCALE;
float _MZXUI_POSTERIZE;
float _MZXUI_OUTBASE;
float _MZXUI_OUTBASE8DIR;
float _MZXUI_OUTTEX;
float _MZXUI_OUTDIST;
float _MZXUI_ONLYINNEROUTLINE;
float _MZXUI_POSTERIZEOUTLINE;
sampler2D _GlowTex,_FadeTex,_FadeBurnTex,_DistortTex,_OverlayTex,_ShineMask,_OutlineTex,_OutlineDistortTex;
float4 _FadeTex_ST,_DistortTex_ST,_OverlayTex_ST,_OutlineTex_ST,_OutlineDistortTex_ST;
half4 _GlowColor,_FadeBurnColor,_OverlayColor,_ShineColor,_GradTopLeftCol,_GradTopRightCol,_GradBotLeftCol,_GradBotRightCol,_GreyscaleTintColor,_OutlineColor,_InnerOutlineColor;
float _Alpha,_Glow,_GlowGlobal,_FadeAmount,_FadeBurnWidth,_FadeBurnTransition,_FadeBurnGlow;
float _DistortAmount,_DistortTexXSpeed,_DistortTexYSpeed,_TextureScrollXSpeed,_TextureScrollYSpeed,_ZoomUvAmount,_OffsetUvX,_OffsetUvY;
float _OverlayGlow,_OverlayBlend,_ShineLocation,_ShineRotate,_ShineWidth,_ShineGlow;
float _AlphaRoundThreshold,_AlphaCutoffValue,_HsvShift,_HsvSaturation,_HsvBright,_Contrast,_Brightness;
float _GradBlend,_GradBoostX,_GradBoostY,_GradIsRadial,_GreyscaleLuminosity,_GreyscaleBlend;
float _BlurIntensity,_ClipUvLeft,_ClipUvRight,_ClipUvUp,_ClipUvDown,_RoundWaveStrength,_RoundWaveSpeed;
float _PosterizeNumColors,_PosterizeGamma,_OutlineWidth,_OutlinePixelWidth,_OutlineAlpha,_OutlineGlow,_OnlyOutline;
float _OutlineTexXSpeed,_OutlineTexYSpeed,_OutlineDistortAmount,_OutlineDistortTexXSpeed,_OutlineDistortTexYSpeed;
float _InnerOutlineThickness,_InnerOutlineAlpha,_InnerOutlineGlow;
half3 Hue(half3 c,float degrees) {
 float a=radians(degrees);float s=sin(a),co=cos(a);const float3 axis=float3(.577350269,.577350269,.577350269);
 return c*co+cross(axis,c)*s+axis*dot(axis,c)*(1-co);
}
half4 Sprite(float2 uv) {return SampleUI(uv);}
#include "Assets/MZX/Rendering/Shaders/OriginalUIPinch.hlsl"
#include "Assets/MZX/Rendering/Shaders/OriginalUIStarFill.hlsl"
#include "Assets/MZX/Rendering/Shaders/OriginalUIConstellationBackground.hlsl"
half4 frag(v2f i):SV_Target {
 if(_MZXUI_NATIVE_CONSTELLATION_BACKGROUND>.5)return OriginalConstellationBackgroundSprite(i);
 if(_MZXUI_PINCH>.5)return OriginalPinchSprite(i);
 if(_MZXUI_NATIVE_STARFILL>.5)return OriginalStarFillSprite(i);
 float t=UITime();i.uv=LocalUI(i.uv);float2 uv=i.uv;
 if(_MZXUI_OFFSETUV>.5)uv+=float2(_OffsetUvX,_OffsetUvY);
 if(_MZXUI_ZOOMUV>.5)uv=(uv-.5)*_ZoomUvAmount+.5;
 if(_MZXUI_TEXTURESCROLL>.5)uv=frac(uv+t*float2(_TextureScrollXSpeed,_TextureScrollYSpeed));
 if(_MZXUI_ROUNDWAVEUV>.5){float2 d=uv-.5;uv+=normalize(d+1e-5)*sin(length(d)*18-t*_RoundWaveSpeed*6.283)*_RoundWaveStrength*.03;}
 if(_MZXUI_DISTORT>.5){float2 n=tex2D(_DistortTex,uv*_DistortTex_ST.xy+_DistortTex_ST.zw+t*float2(_DistortTexXSpeed,_DistortTexYSpeed)).rg;uv+=(n*2-1)*_DistortAmount*.05;}
 uv=uv*_MainTex_ST.xy+_MainTex_ST.zw;half4 c=Sprite(uv)*i.color;
 if(_MZXUI_BLUR>.5){float2 d=_MainTex_TexelSize.xy*_BlurIntensity*.1;c=(c*4+Sprite(uv+float2(d.x,0))+Sprite(uv-float2(d.x,0))+Sprite(uv+float2(0,d.y))+Sprite(uv-float2(0,d.y)))/8;}
 if(_MZXUI_GRADIENT>.5||_MZXUI_GRADIENT2COL>.5){
  float2 g=saturate((i.uv-.5)*float2(_GradBoostX,_GradBoostY)+.5);
  if(_GradIsRadial>.5)g.y=saturate(length(i.uv-.5)*2);
  half4 gradient=_MZXUI_GRADIENT2COL>.5?lerp(_GradBotLeftCol,_GradTopLeftCol,g.y):lerp(lerp(_GradBotLeftCol,_GradBotRightCol,g.x),lerp(_GradTopLeftCol,_GradTopRightCol,g.x),g.y);
  c*=lerp(half4(1,1,1,1),gradient,_GradBlend);
 }
 if(_MZXUI_HSV>.5){c.rgb=max(0,Hue(c.rgb,_HsvShift));half l=dot(c.rgb,half3(.299,.587,.114));c.rgb=lerp(l.xxx,c.rgb,_HsvSaturation)*_HsvBright;}
 if(_MZXUI_GREYSCALE>.5){half l=dot(c.rgb,half3(.299,.587,.114))+_GreyscaleLuminosity;c.rgb=lerp(c.rgb,l*_GreyscaleTintColor.rgb,_GreyscaleBlend);}
 if(_MZXUI_CONTRAST>.5)c.rgb=max(0,(c.rgb-.5)*_Contrast+.5+_Brightness);
 if(_MZXUI_POSTERIZE>.5){float steps=max(2,_PosterizeNumColors);c.rgb=pow(floor(pow(max(c.rgb,0),_PosterizeGamma)*steps)/steps,1/max(.01,_PosterizeGamma));}
 if(_MZXUI_OVERLAY>.5||_MZXUI_OVERLAYMULT>.5){half4 o=tex2D(_OverlayTex,uv*_OverlayTex_ST.xy+_OverlayTex_ST.zw)*_OverlayColor;half3 rgb=o.rgb*_OverlayGlow;c.rgb=lerp(c.rgb,_MZXUI_OVERLAYMULT>.5?c.rgb*rgb:rgb,saturate(_OverlayBlend)*o.a);}
 if(_MZXUI_GLOW>.5)c.rgb+=c.rgb*tex2D(_GlowTex,uv).rgb*_GlowColor.rgb*_Glow*_GlowGlobal;
 if(_MZXUI_SHINE>.5){float2 d=i.uv-.5;float position=d.x*cos(_ShineRotate)+d.y*sin(_ShineRotate)+.5;float shine=1-smoothstep(0,max(.001,_ShineWidth),abs(position-_ShineLocation));c.rgb+=shine*_ShineColor.rgb*_ShineGlow*tex2D(_ShineMask,uv).r;}
 if(_MZXUI_FADE>.5){float f=tex2D(_FadeTex,i.uv*_FadeTex_ST.xy+_FadeTex_ST.zw).r-_FadeAmount;float edge=1-smoothstep(_FadeBurnWidth,_FadeBurnWidth+max(.001,_FadeBurnTransition),f);c.a*=smoothstep(0,max(.001,fwidth(f)),f);c.rgb=lerp(c.rgb,_FadeBurnColor.rgb*_FadeBurnGlow*tex2D(_FadeBurnTex,uv).rgb,edge*step(0,_FadeAmount));}
 // ONLYINNEROUTLINE_ON is a modifier, not an enable keyword. No exported UI
 // material enables INNEROUTLINE_ON; OUTBASE_ON alone enables this outline path.
 if(_MZXUI_OUTBASE>.5){
  float2 delta=max(_MainTex_TexelSize.xy*_OutlinePixelWidth,_OutlineWidth.xx);half n=0;
  n=max(max(Sprite(uv+float2(delta.x,0)).a,Sprite(uv-float2(delta.x,0)).a),max(Sprite(uv+float2(0,delta.y)).a,Sprite(uv-float2(0,delta.y)).a));
  if(_MZXUI_OUTBASE8DIR>.5){n=max(n,max(max(Sprite(uv+delta).a,Sprite(uv-delta).a),max(Sprite(uv+float2(delta.x,-delta.y)).a,Sprite(uv+float2(-delta.x,delta.y)).a)));}
  float2 ou=uv*_OutlineTex_ST.xy+_OutlineTex_ST.zw+t*float2(_OutlineTexXSpeed,_OutlineTexYSpeed);
  if(_MZXUI_OUTDIST>.5)ou+=(tex2D(_OutlineDistortTex,uv*_OutlineDistortTex_ST.xy+_OutlineDistortTex_ST.zw+t*float2(_OutlineDistortTexXSpeed,_OutlineDistortTexYSpeed)).rg*2-1)*_OutlineDistortAmount;
  half3 outcol=_OutlineColor.rgb*_OutlineGlow;if(_MZXUI_OUTTEX>.5)outcol*=tex2D(_OutlineTex,ou).rgb;if(_MZXUI_POSTERIZEOUTLINE>.5){float levels=max(2,_PosterizeNumColors);outcol=floor(max(0,outcol)*levels)/levels;}
  if(_MZXUI_ONLYINNEROUTLINE>.5){float2 q=_MainTex_TexelSize.xy*_InnerOutlineThickness;half mn=min(min(Sprite(uv+float2(q.x,0)).a,Sprite(uv-float2(q.x,0)).a),min(Sprite(uv+float2(0,q.y)).a,Sprite(uv-float2(0,q.y)).a));c=half4(_InnerOutlineColor.rgb*_InnerOutlineGlow,c.a*(1-mn)*_InnerOutlineAlpha);}
  else {half a=saturate(n-c.a)*_OutlineAlpha;c.rgb=lerp(outcol,c.rgb,c.a);c.a=max(c.a,a);if(_OnlyOutline>.5)c.a=a;}
 }
 if(_MZXUI_ALPHAROUND>.5)c.a=_AlphaRoundThreshold<=0?i.color.a:smoothstep(_AlphaRoundThreshold-max(.001,fwidth(c.a)),_AlphaRoundThreshold+max(.001,fwidth(c.a)),c.a);
 if(_MZXUI_ALPHACUTOFF>.5)clip(c.a-_AlphaCutoffValue);
 if(_MZXUI_CLIPPING>.5)c.a*=step(_ClipUvLeft,i.uv.x)*step(i.uv.x,1-_ClipUvRight)*step(_ClipUvDown,i.uv.y)*step(i.uv.y,1-_ClipUvUp);
 c.a*=saturate(_Alpha);return ClipUI(c,i);
}
