using UnityEngine;

namespace Regrow {
 // Small cached textures; scenery and UI share these shapes without imported packages.
 internal static class StorybookArt {
  internal enum Shape { Gradient, Panel, Mushroom, Flower, Bubble, Vignette }
  static readonly Sprite[] sprites=new Sprite[6];
  internal static Sprite Get(Shape shape){
   int index=(int)shape;if(sprites[index])return sprites[index];const int size=128;
   var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Storybook "+shape,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};
   var pixels=new Color[size*size];
   for(int y=0;y<size;y++)for(int x=0;x<size;x++){
    float u=(x+.5f)/size,v=(y+.5f)/size,px=u*2-1,py=v*2-1;
    float radius=Mathf.Sqrt(px*px+py*py),alpha=1,shade=1;
    switch(shape){
     case Shape.Gradient:shade=Mathf.Lerp(.38f,1,Mathf.SmoothStep(0,1,v));break;
     case Shape.Panel:
      float dx=Mathf.Max(Mathf.Abs(px)-.64f,0),dy=Mathf.Max(Mathf.Abs(py)-.64f,0);
      alpha=Mathf.Clamp01((.35f-Mathf.Sqrt(dx*dx+dy*dy))*64);shade=.94f+.06f*v;break;
     case Shape.Mushroom:
      float cap=px*px/.92f+Mathf.Pow((py+.08f)/.72f,2);
      alpha=Mathf.Clamp01((1-cap)*32)*Mathf.Clamp01((py+.24f)*64);
      shade=.72f+.28f*v;
      if(Mathf.Sin(px*18+py*5)>.87f&&py>.06f)shade=1;break;
     case Shape.Flower:
      float edge=.64f+.18f*Mathf.Cos(Mathf.Atan2(py,px)*5);
      alpha=Mathf.Clamp01((edge-radius)*64);shade=.77f+.23f*v;break;
     case Shape.Bubble:
      alpha=Mathf.Clamp01((.92f-radius)*64)*Mathf.Clamp01((radius-.77f)*45)*(.32f+.68f*v);break;
     case Shape.Vignette:
      alpha=Mathf.Pow(Mathf.Clamp01(Mathf.Max(Mathf.Abs(px),Mathf.Abs(py))-.38f)/.62f,2)*.085f;break;
    }
    pixels[y*size+x]=new Color(shade,shade,shade,alpha);
   }
   texture.SetPixels(pixels);texture.Apply(false,true);
   sprites[index]=Sprite.Create(texture,new Rect(0,0,size,size),Vector2.one*.5f,size,0,SpriteMeshType.FullRect,
    shape==Shape.Panel?new Vector4(24,24,24,24):Vector4.zero);
   sprites[index].name=texture.name;sprites[index].hideFlags=HideFlags.DontSave;return sprites[index];
  }
  internal static Sprite TraitIcon(TraitType trait){
   return CreatureVisualArt.Get(trait==TraitType.Clinger?CreatureVisualArt.Part.Root:
    trait==TraitType.Gills?CreatureVisualArt.Part.Frill:trait==TraitType.Shell?CreatureVisualArt.Part.Plate:CreatureVisualArt.Part.Membrane);
  }
 }
}
