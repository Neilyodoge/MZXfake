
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

half4 _TickColor;float _MaxValue,_BigTickSepValue,_SmallTickSepValue,_BigTickPixelWidth,_SmallTickPixelWidth;
float Tick(float value,float spacing,float pixels,float derivative){
 if(spacing<=0||pixels<=0)return 0;
 float nearest=round(value/spacing)*spacing;float distance=abs(value-nearest)/max(.0001,derivative);
 return (1-smoothstep(max(0,pixels*.5-.5),pixels*.5+.5,distance))*step(.001,nearest)*step(nearest,_MaxValue-.001);
}
half4 frag(v2f i):SV_Target {
 i.uv=LocalUI(i.uv);half4 c=SampleUI(i.uv)*i.color;float value=i.uv.x*max(0,_MaxValue),derivative=fwidth(value);
 float big=Tick(value,_BigTickSepValue,_BigTickPixelWidth,derivative);float small=Tick(value,_SmallTickSepValue,_SmallTickPixelWidth,derivative)*step(i.uv.y,.45);
 float a=saturate(max(big,small)*_TickColor.a);c.rgb=_TickColor.rgb;c.a*=a;return ClipUI(c,i);
}
