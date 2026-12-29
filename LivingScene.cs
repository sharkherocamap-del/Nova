using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
namespace Nova {
// Native retained-mode WPF 3D. Geometry is generated once and shared; only
// transforms, materials and the small visor drawing change during animation.
sealed class LivingScene {
 public readonly Viewport3D View;
 readonly Model3DGroup head=new Model3DGroup();
 readonly AxisAngleRotation3D yaw=new AxisAngleRotation3D(new Vector3D(0,1,0),0), pitch=new AxisAngleRotation3D(new Vector3D(1,0,0),0), roll=new AxisAngleRotation3D(new Vector3D(0,0,1),0);
 readonly TranslateTransform3D bob=new TranslateTransform3D();
 readonly GeometryModel3D shell,earL,earR,visor;
 readonly Model3DGroup earDetails=new Model3DGroup(),customAntenna=new Model3DGroup(),customGlasses=new Model3DGroup();
 string workshopKey="";
 static readonly System.Collections.Generic.Dictionary<string,MeshGeometry3D> ShapedMeshes=new System.Collections.Generic.Dictionary<string,MeshGeometry3D>();
 readonly Model3DGroup accessories=new Model3DGroup(),phones=new Model3DGroup(),wave=new Model3DGroup(),antenna=new Model3DGroup(),seasonal=new Model3DGroup();
 readonly AxisAngleRotation3D waveRotation=new AxisAngleRotation3D(new Vector3D(0,0,1),0);
 readonly DirectionalLight rim=new DirectionalLight(Color.FromRgb(80,145,195),new Vector3D(.9,.25,1));
 readonly MaterialGroup visorMaterial=new MaterialGroup();
 readonly EmissiveMaterial display=new EmissiveMaterial();
 readonly DiffuseMaterial baseVisor=new DiffuseMaterial(Brushes.Black);
 static readonly MeshGeometry3D Ball=Surface(24,14,false), Screen=Surface(24,16,true), Ring=RingMesh(), Cone=ConeMesh(), SantaHat=SantaHatMesh(), WizardHat=WizardHatMesh();
 static readonly Material Dark=Mat(Color.FromRgb(39,54,73),40), Metal=Mat(Color.FromRgb(119,148,174),65), Blue=Lit(Color.FromRgb(83,223,249)), Gold=Mat(Color.FromRgb(245,185,65),50), Pink=Mat(Color.FromRgb(240,114,156),35);
 static readonly Material FestRed=Mat(Color.FromRgb(210,43,62),35),FestDarkRed=Mat(Color.FromRgb(145,25,42),40),FestWhite=Mat(Color.FromRgb(242,248,255),20),FestPurple=Mat(Color.FromRgb(73,42,108),40),FestViolet=Mat(Color.FromRgb(155,91,221),45),FestOrange=Mat(Color.FromRgb(248,143,48),35),FestGreen=Mat(Color.FromRgb(81,161,99),30);
 static readonly Material WizardCloth=Mat(Color.FromRgb(69,54,48),9),WizardBand=Mat(Color.FromRgb(91,36,42),18),WizardBrim=Mat(Color.FromRgb(53,41,37),9);
 string accessory="",faceKey="",seasonKey="",seasonLevel="",seasonShape="";
 bool focus;
 public LivingScene(){
  View=new Viewport3D{IsHitTestVisible=false,ClipToBounds=true};
  View.Camera=new PerspectiveCamera(new Point3D(0,0,6.9),new Vector3D(0,0,-1),new Vector3D(0,1,0),27);
  var world=new Model3DGroup();world.Children.Add(new AmbientLight(Color.FromRgb(105,115,135)));
  world.Children.Add(new DirectionalLight(Color.FromRgb(245,248,255),new Vector3D(-.65,-.9,-1.3)));
  world.Children.Add(rim);
  world.Children.Add(new DirectionalLight(Color.FromRgb(95,100,125),new Vector3D(.8,-.35,-.5)));
  var transforms=new Transform3DGroup();transforms.Children.Add(new RotateTransform3D(yaw));transforms.Children.Add(new RotateTransform3D(pitch));transforms.Children.Add(new RotateTransform3D(roll));transforms.Children.Add(bob);head.Transform=transforms;world.Children.Add(head);
  shell=Ellipsoid(head,0,0,0,1.06,.90,.72,Metal);
  earL=Ellipsoid(head,-1.04,0,0,.19,.34,.34,Metal);earR=Ellipsoid(head,1.04,0,0,.19,.34,.34,Metal);
  foreach(double x in new[]{-1.14,1.14}){Ellipsoid(earDetails,x,0,.035,.10,.26,.27,Dark);Ellipsoid(earDetails,x,.015,.26,.065,.14,.06,Blue);}head.Children.Add(earDetails);head.Children.Add(customAntenna);head.Children.Add(customGlasses);
  Ellipsoid(antenna,0,.86,0,.065,.18,.065,Metal);Ellipsoid(antenna,0,1.02,0,.105,.105,.105,Blue);head.Children.Add(antenna);
  visorMaterial.Children.Add(baseVisor);visorMaterial.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(100,125,150)),75));visorMaterial.Children.Add(display);
  visor=new GeometryModel3D(Screen,visorMaterial);head.Children.Add(visor);
  head.Children.Add(accessories);head.Children.Add(phones);head.Children.Add(seasonal);
  Ellipsoid(wave,0,.16,0,.09,.25,.09,Metal);Ellipsoid(wave,0,.41,0,.14,.13,.09,Blue);
  var wt=new Transform3DGroup();wt.Children.Add(new RotateTransform3D(waveRotation));wt.Children.Add(new TranslateTransform3D(1.16,-.27,.18));wave.Transform=wt;
  var visual=new ModelVisual3D{Content=world};View.Children.Add(visual);
 }
 static Material Mat(Color c,double shine){var m=new MaterialGroup();m.Children.Add(new DiffuseMaterial(new SolidColorBrush(c)));m.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(170,182,198)),shine));m.Freeze();return m;}
 static Material Lit(Color c){var m=new MaterialGroup();m.Children.Add(new DiffuseMaterial(new SolidColorBrush(c)));m.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromArgb(170,c.R,c.G,c.B))));m.Freeze();return m;}
 static GeometryModel3D Model(Model3DGroup parent,MeshGeometry3D mesh,Material mat,double x,double y,double z,double sx,double sy,double sz){var g=new Transform3DGroup();g.Children.Add(new ScaleTransform3D(sx,sy,sz));g.Children.Add(new TranslateTransform3D(x,y,z));var model=new GeometryModel3D(mesh,mat){Transform=g};parent.Children.Add(model);return model;}
 static GeometryModel3D Ellipsoid(Model3DGroup p,double x,double y,double z,double sx,double sy,double sz,Material m){return Model(p,Ball,m,x,y,z,sx,sy,sz);}
 static MeshGeometry3D Surface(int cols,int rows,bool visor){var m=new MeshGeometry3D();for(int j=0;j<=rows;j++){double v=(double)j/rows;for(int i=0;i<=cols;i++){double u=(double)i/cols;double a=(u-.5)*(visor?1.98:2*Math.PI),b=(.5-v)*(visor?1.36:Math.PI);if(visor){ // rounded corners; all vertices sit slightly outside shell
 double edge=Math.Abs(2*u-1);b*=1-.16*Math.Pow(edge,8);
 }double x=Math.Cos(b)*Math.Sin(a),y=Math.Sin(b),z=Math.Cos(b)*Math.Cos(a);m.Positions.Add(visor?new Point3D(x*1.078,y*.918,z*.738):new Point3D(x,y,z));var normal=visor?new Vector3D(x/1.078,y/.918,z/.738):new Vector3D(x,y,z);normal.Normalize();m.Normals.Add(normal);m.TextureCoordinates.Add(new Point(u,v));}}
 for(int j=0;j<rows;j++)for(int i=0;i<cols;i++){int a=j*(cols+1)+i,b=a+cols+1;if(visor||j>0){m.TriangleIndices.Add(a);m.TriangleIndices.Add(b);m.TriangleIndices.Add(a+1);}if(visor||j<rows-1){m.TriangleIndices.Add(a+1);m.TriangleIndices.Add(b);m.TriangleIndices.Add(b+1);}}m.Freeze();return m;}
 static MeshGeometry3D RingMesh(){var m=new MeshGeometry3D();const int n=32,k=8;for(int i=0;i<=n;i++){double a=2*Math.PI*i/n;for(int j=0;j<=k;j++){double b=2*Math.PI*j/k;double r=1+.075*Math.Cos(b);m.Positions.Add(new Point3D(r*Math.Cos(a),.075*Math.Sin(b),r*Math.Sin(a)));m.Normals.Add(new Vector3D(Math.Cos(a)*Math.Cos(b),Math.Sin(b),Math.Sin(a)*Math.Cos(b)));}}for(int i=0;i<n;i++)for(int j=0;j<k;j++){int a=i*(k+1)+j,b=a+k+1;foreach(int t in new[]{a,a+1,b,a+1,b+1,b})m.TriangleIndices.Add(t);}m.Freeze();return m;}
 static MeshGeometry3D ConeMesh(){var mesh=new MeshGeometry3D();const int n=32;for(int i=0;i<n;i++){double a=2*Math.PI*i/n,b=2*Math.PI*(i+1)/n;var p=new Point3D(Math.Cos(a),0,Math.Sin(a));var q=new Point3D(Math.Cos(b),0,Math.Sin(b));int k=mesh.Positions.Count;mesh.Positions.Add(p);mesh.Positions.Add(new Point3D(0,1,0));mesh.Positions.Add(q);var na=new Vector3D(Math.Cos(a),1,Math.Sin(a));na.Normalize();var nb=new Vector3D(Math.Cos(b),1,Math.Sin(b));nb.Normalize();var nt=na+nb;nt.Normalize();mesh.Normals.Add(na);mesh.Normals.Add(nt);mesh.Normals.Add(nb);mesh.TriangleIndices.Add(k);mesh.TriangleIndices.Add(k+1);mesh.TriangleIndices.Add(k+2);k=mesh.Positions.Count;mesh.Positions.Add(new Point3D(0,0,0));mesh.Positions.Add(p);mesh.Positions.Add(q);for(int j=0;j<3;j++){mesh.Normals.Add(new Vector3D(0,-1,0));mesh.TriangleIndices.Add(k+j);}}mesh.Freeze();return mesh;}
 // A tapered cloth mesh with a rounded crown and gravity-drooping right tip.
 static MeshGeometry3D SantaHatMesh(){
  double[,] profile={{0,.89,.59,.45},{-.04,1.02,.52,.40},{-.01,1.16,.40,.32},{.13,1.25,.30,.24},{.34,1.27,.22,.18},{.53,1.19,.16,.13},{.66,1.06,.115,.10},{.73,.91,.075,.07},{.77,.78,.035,.035}};
  return ClothMesh(profile);
 }
 // Crooked, tapered felt hat; the tip bends sideways rather than pointing straight up.
 static MeshGeometry3D WizardHatMesh(){
  double[,] profile={{0,.025,.55,.40},{-.035,.14,.47,.35},{-.065,.27,.34,.27},{-.015,.40,.23,.17},{.12,.53,.13,.105},{.27,.50,.067,.055},{.39,.41,.033,.030},{.46,.42,.006,.006}};
  return ClothMesh(profile);
 }
 static MeshGeometry3D ClothMesh(double[,] profile){
  var m=new MeshGeometry3D();const int sides=32,sub=4;
  int count=profile.GetLength(0),rings=(count-1)*sub+1;
  for(int k=0;k<rings;k++){int i=Math.Min(count-2,k/sub);double t=(k-i*sub)/(double)sub;double x=profile[i,0]+(profile[i+1,0]-profile[i,0])*t,y=profile[i,1]+(profile[i+1,1]-profile[i,1])*t,rx=profile[i,2]+(profile[i+1,2]-profile[i,2])*t,rz=profile[i,3]+(profile[i+1,3]-profile[i,3])*t;
   int lo=Math.Max(0,i-1);var before=new Vector3D(profile[i+1,0]-profile[lo,0],profile[i+1,1]-profile[lo,1],0);int next=Math.Min(count-1,i+2);var after=new Vector3D(profile[next,0]-profile[i,0],profile[next,1]-profile[i,1],0);var tangent=before*(1-t)+after*t;tangent.Normalize();var side=new Vector3D(tangent.Y,-tangent.X,0);
   for(int j=0;j<=sides;j++){double a=2*Math.PI*j/sides,ca=Math.Cos(a),sa=Math.Sin(a);var normal=side*ca+new Vector3D(0,0,sa);normal.Normalize();double fold=1+.035*Math.Cos(a*5)*(1-k/(double)rings);m.Positions.Add(new Point3D(x+side.X*rx*ca*fold,y+side.Y*rx*ca*fold,rz*sa*fold));m.Normals.Add(normal);m.TextureCoordinates.Add(new Point(j/(double)sides,k/(double)(rings-1)));}
  }
  for(int k=0;k<rings-1;k++)for(int j=0;j<sides;j++){int a=k*(sides+1)+j,b=a+sides+1;foreach(int v in new[]{a,b,a+1,a+1,b,b+1})m.TriangleIndices.Add(v);}m.Freeze();return m;
 }
 void Seasonal(Face f){string hatShape=(f.Season=="Christmas"||f.Season=="Wizard")&&f.CustomAppearance!=null&&f.CustomAppearance.Enabled?f.CustomAppearance.Shape:"Round";if(f.Season==seasonKey&&f.SeasonIntensity==seasonLevel&&hatShape==seasonShape)return;seasonKey=f.Season;seasonLevel=f.SeasonIntensity;seasonShape=hatShape;seasonal.Children.Clear();bool festive=f.SeasonIntensity=="Festive";if(f.Season=="Classic"){if((f.CustomAppearance==null||!f.CustomAppearance.Enabled)&&!head.Children.Contains(antenna))head.Children.Add(antenna);return;}head.Children.Remove(antenna);
  switch(f.Season){
   case "Christmas":
    var hat=new Model3DGroup();seasonal.Children.Add(hat);double hatWidth=hatShape=="Oval"?.86:hatShape=="Capsule"?1.08:1;double hatY=hatShape=="Oval"?.10:hatShape=="Capsule"?-.25:hatShape=="Rounded square"?-.07:0;var hatTransform=new Transform3DGroup();hatTransform.Children.Add(new ScaleTransform3D(hatWidth,.82,1));hatTransform.Children.Add(new TranslateTransform3D(0,hatY+.86*.18,0));hat.Transform=hatTransform;
    Ellipsoid(hat,0,.86,.02,.65,.095,.50,FestWhite);Model(hat,SantaHat,FestRed,0,0,0,1,1,1);Ellipsoid(hat,.77,.74,0,.11,.12,.11,FestWhite);
    if(festive){Ellipsoid(seasonal,0,-.77,.08,.57,.105,.49,FestRed);Ellipsoid(seasonal,.30,-.90,.39,.095,.20,.065,FestRed);}break;
   case "Wizard":
    var wizardFit=WizardRules.Fit(hatShape);var wizardHat=new Model3DGroup();seasonal.Children.Add(wizardHat);
    var wizardTransform=new Transform3DGroup();wizardTransform.Children.Add(new ScaleTransform3D(wizardFit.NativeWidth,wizardFit.NativeHeight,1));wizardTransform.Children.Add(new TranslateTransform3D(0,wizardFit.NativeY,0));wizardHat.Transform=wizardTransform;
    // Wide brim, soft crown, burgundy belt and antiqued brass buckle; the base follows the head.
    Ellipsoid(wizardHat,0,0,.025,.80,.075,.52,WizardBrim);
    Model(wizardHat,WizardHat,WizardCloth,0,0,0,1,1,1);
    Ellipsoid(wizardHat,0,.075,.014,.55,.075,.41,WizardBand);
    Ellipsoid(wizardHat,0,.072,.405,.115,.074,.033,Gold);
    Ellipsoid(wizardHat,0,.072,.431,.064,.040,.014,WizardBand);
    Ellipsoid(wizardHat,.015,.072,.445,.012,.041,.009,Gold);
    if(festive){Ellipsoid(wizardHat,-.27,.22,.28,.021,.021,.016,Gold);Ellipsoid(wizardHat,-.16,.30,.22,.016,.016,.014,Gold);}
    break;
   case "Tet":
    Ellipsoid(seasonal,0,.91,0,.60,.17,.49,FestDarkRed);Ellipsoid(seasonal,0,1.04,0,.52,.20,.42,FestRed);Ellipsoid(seasonal,0,.96,0,.54,.036,.45,Gold);Ellipsoid(seasonal,0,.97,.46,.10,.10,.028,Gold);
    if(festive){Ellipsoid(seasonal,.91,-.64,.39,.16,.27,.045,FestRed);Ellipsoid(seasonal,.91,-.60,.44,.07,.07,.016,Gold);}break;
   case "Halloween":
    Ellipsoid(seasonal,0,.86,0,.76,.075,.60,FestPurple);Model(seasonal,Cone,FestPurple,0,.88,0,.48,.48,.38);Ellipsoid(seasonal,0,.94,0,.44,.055,.35,FestViolet);Ellipsoid(seasonal,0,.94,.35,.11,.075,.035,Gold);Ellipsoid(seasonal,0,.94,.383,.055,.038,.019,FestPurple);
    if(festive){Ellipsoid(seasonal,.91,-.73,.36,.22,.21,.16,FestOrange);Ellipsoid(seasonal,.91,-.73,.42,.14,.21,.13,FestOrange);Ellipsoid(seasonal,.91,-.52,.36,.045,.07,.045,FestGreen);Ellipsoid(seasonal,.85,-.69,.54,.032,.035,.02,Dark);Ellipsoid(seasonal,.97,-.69,.54,.032,.035,.02,Dark);Ellipsoid(seasonal,.91,-.78,.54,.075,.024,.02,Dark);}break;
   case "Birthday":
    Model(seasonal,Cone,FestViolet,0,.84,0,.44,.51,.36);Ellipsoid(seasonal,0,.90,0,.39,.04,.33,Gold);Ellipsoid(seasonal,0,1.08,0,.24,.032,.20,Gold);Ellipsoid(seasonal,0,1.35,0,.085,.085,.085,Pink);
    if(festive){Ellipsoid(seasonal,-1.05,.45,.22,.13,.22,.13,Blue);Ellipsoid(seasonal,1.05,.51,.22,.14,.23,.14,Pink);Ellipsoid(seasonal,-1.05,.15,.22,.012,.15,.012,FestWhite);Ellipsoid(seasonal,1.05,.20,.22,.012,.15,.012,FestWhite);}break;
  }
 }
 static Color Skin(string s){switch(s){case "Midnight":return Color.FromRgb(52,65,86);case "Mint":return Color.FromRgb(130,205,180);case "Sunset":return Color.FromRgb(227,151,105);case "Violet":return Color.FromRgb(169,145,217);case "Retro":return Color.FromRgb(211,192,153);case "Aurora":return Color.FromRgb(130,166,216);case "Solar":return Color.FromRgb(227,185,79);default:return Color.FromRgb(217,230,242);}}
 void Cosmetics(string next,bool work){if(next==accessory&&focus==work)return;accessory=next;focus=work;accessories.Children.Clear();phones.Children.Clear();switch(next){case "Halo":Model(accessories,Ring,Gold,0,1.14,0,.59,.6,.59);break;case "Bow":Ellipsoid(accessories,-.59,.74,.45,.18,.095,.08,Pink);Ellipsoid(accessories,-.29,.74,.45,.18,.095,.08,Pink);Ellipsoid(accessories,-.44,.74,.49,.085,.085,.08,Gold);break;case "Crown":Model(accessories,Ring,Gold,.38,.78,.14,.28,1,.28);for(int i=0;i<5;i++){double a=2*Math.PI*i/5;Ellipsoid(accessories,.38+.23*Math.Cos(a),.93,.14+.23*Math.Sin(a),.065,.20,.065,Gold);}break;case "Star pin":for(int i=0;i<5;i++){double a=2*Math.PI*i/5;Ellipsoid(accessories,.7+.12*Math.Sin(a),.52+.12*Math.Cos(a),.48,.075,.075,.055,Gold);}Ellipsoid(accessories,.7,.52,.51,.105,.105,.055,Gold);break;}
 if(work){foreach(double x in new[]{-1.15,1.15})Ellipsoid(phones,x,0,0,.16,.39,.37,Dark); // band is a vertical ring, mostly occluded by shell
 var band=Model(phones,Ring,Dark,0,.02,0,1.09,.85,1.03);var g=new Transform3DGroup();g.Children.Add(new ScaleTransform3D(1.09,1,1.04));g.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,0),90)));g.Children.Add(new TranslateTransform3D(0,.02,0));band.Transform=g;}
 }
 static MeshGeometry3D Shaped(string shape,bool isVisor){if(shape=="Round")return isVisor?Screen:Ball;string key=shape+"|"+isVisor;MeshGeometry3D found;if(ShapedMeshes.TryGetValue(key,out found))return found;var source=isVisor?Screen:Ball;var mesh=new MeshGeometry3D();double exponent=shape=="Rounded square"?.43:shape=="Angular"?1.75:shape=="Capsule"?.65:1;double sx=shape=="Oval"?.77:shape=="Capsule"?1.12:1,sy=shape=="Oval"?1.12:shape=="Capsule"?.72:shape=="Rounded square"?.92:1;foreach(var p in source.Positions){double x=p.X/(isVisor?1.078:1),y=p.Y/(isVisor?.918:1),z=p.Z/(isVisor?.738:1);mesh.Positions.Add(new Point3D(AppearanceRules.SignedPower(x,exponent)*sx*(isVisor?1.078:1),AppearanceRules.SignedPower(y,exponent)*sy*(isVisor?.918:1),AppearanceRules.SignedPower(z,exponent)*(isVisor?.738:1)));var normal=new Vector3D(AppearanceRules.SignedPower(x,2-exponent)/sx/(isVisor?1.078:1),AppearanceRules.SignedPower(y,2-exponent)/sy/(isVisor?.918:1),AppearanceRules.SignedPower(z,2-exponent)/(isVisor?.738:1));if(normal.Length>0)normal.Normalize();mesh.Normals.Add(normal);}foreach(var p in source.TextureCoordinates)mesh.TextureCoordinates.Add(p);foreach(int i in source.TriangleIndices)mesh.TriangleIndices.Add(i);mesh.Freeze();ShapedMeshes[key]=mesh;return mesh;}
 static Material WorkshopMaterial(RobotAppearance a){var m=new MaterialGroup();m.Children.Add(new DiffuseMaterial(WorkshopArt.SurfaceMaterial(a)));double shine=a.Material=="Matte"?5:a.Material=="Chrome"?125:a.Material=="Ceramic"?42:a.Material=="Glass"?95:a.Material=="Carbon fiber"?12:70;var tint=a.Material=="Gold"?Color.FromRgb(255,220,140):a.Material=="Matte"?Color.FromRgb(35,40,48):a.Material=="Chrome"?Colors.White:Color.FromRgb(155,185,210);m.Children.Add(new SpecularMaterial(new SolidColorBrush(tint),shine));m.Freeze();return m;}
 void Workshop(Face f){var a=f.CustomAppearance;bool custom=a!=null&&a.Enabled;string key=custom?a.Key+"|"+f.Season:"legacy|"+f.Skin+"|"+f.Season;if(key==workshopKey)return;workshopKey=key;faceKey="";shell.Geometry=Shaped(custom?a.Shape:"Round",false);visor.Geometry=Shaped(custom?a.Shape:"Round",true);var m=custom?WorkshopMaterial(a):Mat(Skin(f.Skin),65);shell.Material=earL.Material=earR.Material=m;baseVisor.Brush=new SolidColorBrush(custom?WorkshopArt.VisorColor(a.Visor):Colors.Black);
  bool ears=!custom||a.Ear!="None";foreach(var ear in new[]{earL,earR}){bool left=ear==earL;double extent=custom&&a.Shape=="Oval"?.83:custom&&a.Shape=="Capsule"?1.10:1.04;double x=left?-extent:extent;var g=new Transform3DGroup();ear.Geometry=custom&&a.Ear=="Fins"?Shaped("Angular",false):Ball;g.Children.Add(new ScaleTransform3D(custom&&a.Ear=="Fins"?.19:custom&&a.Ear=="Circular"?.28:.19,custom&&a.Ear=="Circular"?.28:custom&&a.Ear=="Fins"?.47:custom&&a.Ear=="Headphones"?.43:.34,.34));if(custom&&a.Ear=="Fins")g.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0,0,1),left?22:-22)));g.Children.Add(new TranslateTransform3D(x,0,0));ear.Transform=g;if(ears&&!head.Children.Contains(ear))head.Children.Add(ear);else if(!ears)head.Children.Remove(ear);}
  earDetails.Children.Clear();if(ears){var glow=custom?Lit(WorkshopArt.ColorOf(a.Accent)):Blue;double detail=custom&&a.Shape=="Oval"?.91:custom&&a.Shape=="Capsule"?1.17:1.14;foreach(double x in new[]{-detail,detail}){if(custom&&a.Ear=="Fins"){Ellipsoid(earDetails,x,.10,.20,.045,.27,.065,glow);}else if(custom&&a.Ear=="Circular"){Ellipsoid(earDetails,x,0,.22,.20,.20,.09,Dark);Ellipsoid(earDetails,x,0,.30,.13,.13,.04,glow);}else{Ellipsoid(earDetails,x,0,.035,.10,.26,.27,Dark);Ellipsoid(earDetails,x,.015,.26,.065,.14,.06,glow);}}}
  customAntenna.Children.Clear();customGlasses.Children.Clear();if(custom){head.Children.Remove(antenna);if(f.Season=="Classic"&&a.Antenna!="None"){foreach(double x in a.Antenna=="Double"?new[]{-.22,.22}:new[]{0.0}){double stem=a.Shape=="Oval"?.99:a.Shape=="Capsule"?.65:a.Shape=="Rounded square"?.80:.86;if(a.Antenna!="Orb")Ellipsoid(customAntenna,x,stem,0,.06,.15,.06,m);Ellipsoid(customAntenna,x,a.Antenna=="Orb"?stem+.31:stem+.16,0,.105,.105,.105,Lit(WorkshopArt.ColorOf(a.Accent)));}}if(f.Season=="Classic"&&a.Accessory=="Glasses"){var glow=Lit(WorkshopArt.ColorOf(a.Accent));foreach(double x in new[]{-.28,.28}){Ellipsoid(customGlasses,x,.10,.71,.25,.015,.025,glow);Ellipsoid(customGlasses,x,-.17,.71,.25,.015,.025,glow);}Ellipsoid(customGlasses,0,-.025,.76,.10,.015,.025,glow);}}
  else if(f.Season=="Classic"&&!head.Children.Contains(antenna))head.Children.Add(antenna);
 }
 public void Update(Face f){bool custom=f.CustomAppearance!=null&&f.CustomAppearance.Enabled;
 Cosmetics(f.Season=="Classic"?(custom?f.CustomAppearance.Accessory:f.Accessory):"None",f.WorkFocus||(custom&&(f.CustomAppearance.Ear=="Headphones"||f.CustomAppearance.Accessory=="Headphones")));Seasonal(f);Workshop(f);yaw.Angle=f.Yaw;pitch.Angle=f.Pitch;roll.Angle=f.Mood=="Confused"?8:f.Motion?Math.Sin(f.MotionTime*.96)*1.8:0;bob.OffsetY=(f.Motion?Math.Sin(f.MotionTime*1.12)*.035+(f.Mood=="Bounce"?Math.Abs(Math.Sin(f.MotionTime*3.6))*.065:0):0)-f.DockPose*.045;
 var light=f.Mood=="Overdue"?Color.FromRgb(180,55,65):f.Mood=="Reminder"?Color.FromRgb(185,125,55):f.Mood=="Celebrate"?Color.FromRgb(65,175,110):Color.FromRgb(80,145,195);if(rim.Color!=light)rim.Color=light;
 bool waving=f.Mood=="Wave"&&f.Season!="Wizard";if(waving&&!head.Children.Contains(wave))head.Children.Add(wave);else if(!waving&&head.Children.Contains(wave))head.Children.Remove(wave);if(waving)waveRotation.Angle=-20+Math.Sin(f.MotionTime*9)*22;
 var key=Math.Ceiling(f.DocumentMouth*16)+"|"+f.Mood+"|"+f.Blink+"|"+f.Talking+"|"+(f.Talking||f.Mood=="Scan"?f.Phase%8:0)+"|"+Math.Round(f.EyeX)+"|"+Math.Round(f.EyeY);
 if(key==faceKey)return;faceKey=key;var drawing=new DrawingGroup();using(var d=drawing.Open()){d.DrawRectangle(Brushes.Transparent,null,new Rect(62,96,132,76));f.DrawFeatures(d);}drawing.Freeze();var brush=new DrawingBrush(drawing){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(62,96,132,76),Stretch=Stretch.Fill};brush.Freeze();display.Brush=brush;
 }
}
}

