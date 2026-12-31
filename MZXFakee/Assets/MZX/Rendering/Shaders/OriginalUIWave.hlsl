
#include "UnityCG.cginc"
#include "UnityUI.cginc"
struct appdata { float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; };
struct v2f { float4 vertex:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; float4 local:TEXCOORD1; half4 mask:TEXCOORD2; };
sampler2D _MainTex; float4 _MainTex_ST,_MainTex_TexelSize;
half4 _Color,_TextureSampleAdd; float4 _ClipRect; float _UIMaskSoftnessX,_UIMaskSoftnessY,_MZXUITestTime;
v2f vert(appdata v) {
 v2f o;o.local=v.vertex;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color*_Color;
 float2 pixelSize=o.vertex.w;pixelSize/=abs(mul((float2x2)UNITY_MATRIX_P,_ScreenParams.xy));
 float4 rect=clamp(_ClipRect,-2e10,2e10);
 o.mask=half4(v.vertex.xy*2-rect.xy-rect.zw,.25/(.25*half2(_UIMaskSoftnessX,_UIMaskSoftnessY)+abs(pixelSize)));return o;
}
half4 ClipUI(half4 c,v2f i) {
 #ifdef UNITY_UI_CLIP_RECT
 half2 mask=saturate((_ClipRect.zw-_ClipRect.xy-abs(i.mask.xy))*i.mask.zw);c.a*=mask.x*mask.y;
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

float _GradientSpeedX,_GradientSpeedY,_GradientNoiseScale,_EffectTilingX,_EffectTilingY,_FadeDirection,_FadePower,_QuantitizeAlpha,_PowerAlpha;
float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float noise(float2 p){float2 b=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(b),hash(b+float2(1,0)),f.x),lerp(hash(b+float2(0,1)),hash(b+1),f.x),f.y);}
half4 frag(v2f i):SV_Target{
 i.uv=LocalUI(i.uv);float2 uv=i.uv;float2 n=uv*float2(_EffectTilingX,_EffectTilingY)*max(.01,_GradientNoiseScale)+UITime()*float2(_GradientSpeedX,_GradientSpeedY)*max(.01,_GradientNoiseScale);
 float wave=noise(n)*.65+noise(n*2.03)*.35;
 float coordinate=abs(_FadeDirection)>1.5?uv.y:uv.x;if(_FadeDirection<0)coordinate=1-coordinate;
 float fade=pow(saturate(coordinate+wave*.5-.15),max(.001,_FadePower));float quant=max(1,_QuantitizeAlpha);fade=floor(fade*quant+.5)/quant;
 half4 c=SampleUI(uv)*i.color;c.a*=fade;if(_PowerAlpha>.5)c.a*=c.a;return ClipUI(c,i);
}
