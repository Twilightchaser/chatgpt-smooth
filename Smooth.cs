using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
class Splash:Form {
 Stopwatch watch=new Stopwatch();
 Timer timer=new Timer{Interval=1};
 string mode;
 static float Ease(double t){t=Math.Max(0,Math.Min(1,t));return (float)(t*t*(3-2*t));}
 [System.Runtime.InteropServices.DllImport("winmm.dll")]static extern uint timeBeginPeriod(uint ms);
 [System.Runtime.InteropServices.DllImport("winmm.dll")]static extern uint timeEndPeriod(uint ms);
 bool resolution,ending;
 double next;
 int frames;
 protected override void OnPaintBackground(PaintEventArgs e){}
 protected override void OnFormClosed(FormClosedEventArgs e){
 timer.Stop();timer.Dispose();if(resolution)timeEndPeriod(1);base.OnFormClosed(e);}
 void Tick(){
 double t=watch.Elapsed.TotalSeconds;
 if(t<next)return;
 if(t>=2.9){Finish();return;}
 next=(Math.Floor(t*60)+1)/60.0;
 double alpha=Ease(t/.22)*(1-Ease((t-2.55)/.35));
 if(Math.Abs(Opacity-alpha)>.001)Opacity=alpha;
 Invalidate();
 }
 Splash(string m){
 mode=m; Text="ChatGPT"; FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.CenterScreen;
 AutoScaleMode=AutoScaleMode.None;var area=Screen.FromPoint(Cursor.Position).WorkingArea;int unit=(int)Math.Min(area.Width*.75/16,area.Height*.90/9);int W=16*unit,H=9*unit;ClientSize=new Size(W,H);StartPosition=FormStartPosition.Manual;Location=new Point(area.Left+(area.Width-W)/2,area.Top+(area.Height-H)/2); DoubleBuffered=true;BackColor=Color.FromArgb(10,11,13);Opacity=0;
 using(var shape=new GraphicsPath()){
 foreach(var p in new[]{new Point(0,0),new Point(W-40,0),new Point(W-40,H-40),new Point(0,H-40)})
 shape.AddArc(p.X,p.Y,40,40,180+90*(shape.PointCount/4),90);
 shape.CloseFigure();Region=new Region(shape);}
 Shown+=delegate{resolution=timeBeginPeriod(1)==0;watch.Start();timer.Start();};
 timer.Tick+=delegate{Tick();}; MouseDown+=delegate{Finish();};KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();else if(e.KeyCode==Keys.Space)Finish();};
 }
 void Finish(){
 if(ending)return;ending=true;timer.Stop();Hide();if(mode=="measure"){System.IO.File.WriteAllText("fps.txt",ClientSize+" "+frames+" frames / "+watch.Elapsed.TotalSeconds+" s");Close();return;}
 if(mode!="preview")try{Process.Start("explorer.exe",@"shell:AppsFolder\"+(mode=="classic"?"OpenAI.ChatGPT-Desktop_2p2nqsd0c76g0!ChatGPT":"OpenAI.Codex_2p2nqsd0c76g0!App"));}catch(Exception ex){MessageBox.Show(ex.Message);}
 Close();}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.ScaleTransform(ClientSize.Width/800f,ClientSize.Height/450f);Draw(e.Graphics,watch.Elapsed.TotalSeconds);frames++;}
 static GraphicsPath Mark(){
 var p=new GraphicsPath();
 var geo=System.Windows.Media.Geometry.Parse("M9.205 8.658V6.398C9.205 6.207999999999999 9.277 6.0649999999999995 9.443 5.97L13.986 3.3539999999999996C14.605 2.997 15.342 2.8309999999999995 16.103 2.8309999999999995 18.957 2.8309999999999995 20.765 5.042999999999999 20.765 7.396999999999999 20.765 7.563999999999999 20.765 7.754 20.741 7.943999999999999L16.031 5.184999999999999C15.769877097166454 5.018770726573931 15.436122902833544 5.018770726573931 15.174999999999999 5.184999999999999L9.204999999999998 8.657999999999998ZM19.814 17.458V12.06C19.814 11.727 19.671 11.49 19.385 11.323L13.415000000000003 7.8500000000000005 15.365000000000002 6.732C15.509436636352651 6.636966711590295 15.696563363647352 6.636966711590295 15.841000000000001 6.732L20.384 9.349C21.693 10.109 22.573 11.727 22.573 13.297 22.573 15.105 21.503 16.77 19.813000000000002 17.46ZM7.802 12.703L5.851999999999999 11.561C5.685 11.466 5.6129999999999995 11.323 5.6129999999999995 11.133V5.899C5.6129999999999995 3.354 7.563 1.4269999999999996 10.204 1.4269999999999996 11.204 1.4269999999999996 12.131 1.7599999999999996 12.916 2.3549999999999995L8.23 5.067C7.945 5.2330000000000005 7.8020000000000005 5.471 7.8020000000000005 5.804V12.702ZM12 15.128L9.205 13.558V10.228L12 8.658 14.795 10.228V13.558L12 15.128ZM13.796 22.358C12.796 22.358 11.869 22.026 11.084 21.431L15.77 18.719C16.055 18.553 16.198 18.315 16.198 17.982000000000003V11.084000000000003L18.172 12.226000000000003C18.339000000000002 12.321000000000003 18.41 12.464000000000002 18.41 12.654000000000003V17.887000000000004C18.41 20.432000000000002 16.436 22.359000000000005 13.796 22.359000000000005ZM8.158999999999999 17.055L3.6149999999999993 14.437999999999999C2.3069999999999995 13.677 1.4269999999999992 12.059999999999999 1.4269999999999992 10.489999999999998 1.4206920682432442 8.665181716421763 2.5213583776902597 7.0187304601415175 4.21 6.327V11.75C4.21 12.083 4.353 12.321 4.638 12.488L10.585 15.937 8.635000000000002 17.055C8.490642391512928 17.150296811373632 8.303357608487076 17.150296811373632 8.159000000000002 17.055ZM7.8969999999999985 20.955C5.208999999999998 20.955 3.2349999999999985 18.933999999999997 3.2349999999999985 16.436 3.2349999999999985 16.246 3.2589999999999986 16.056 3.2819999999999987 15.866L7.967999999999998 18.576C8.253999999999998 18.743000000000002 8.538999999999998 18.743000000000002 8.823999999999998 18.576L14.793999999999997 15.128V17.387999999999998C14.793999999999997 17.578 14.723999999999997 17.720999999999997 14.556999999999997 17.816L10.013999999999996 20.432C9.394999999999996 20.788999999999998 8.657999999999996 20.955 7.896999999999996 20.955ZM13.796 23.784999999999997C16.621533571636085 23.785228353365984 19.05713310241591 21.797290929582072 19.622999999999998 19.028999999999996 22.287 18.339 24 15.84 24 13.296 24 11.631 23.287 10.014 22.002 8.847999999999999 22.121 8.347999999999999 22.192 7.848999999999999 22.192 7.349999999999999 22.192 3.948999999999999 19.433 1.4029999999999987 16.246000000000002 1.4029999999999987 15.604000000000003 1.4029999999999987 14.986000000000002 1.4979999999999987 14.366000000000003 1.7129999999999987 13.255997961461482 0.6204085950948597 11.762507462050213 0.005568598581642492 10.205 0 7.379159757026698-0.00013129215051721488 4.943453148584055 1.9883115320062796 4.378 4.757 1.713 5.447 0 7.945 0 10.49 0 12.156 0.713 13.773 1.998 14.938 1.879 15.438 1.808 15.938 1.808 16.437 1.808 19.838 4.567 22.383000000000003 7.754 22.383000000000003 8.395999999999999 22.383000000000003 9.014 22.288000000000004 9.634 22.074 10.744129552650078 23.167014095569844 12.238103507519506 23.781905346096355 13.796 23.787000000000003Z").GetFlattenedPathGeometry(.01,System.Windows.Media.ToleranceType.Absolute);
 foreach(var f in geo.Figures){
 var pts=new System.Collections.Generic.List<PointF>();
 Action<System.Windows.Point> add=q=>pts.Add(new PointF((float)(q.X-12)*6,(float)(q.Y-12)*6));
 add(f.StartPoint);
 foreach(var seg in f.Segments){
 if(seg is System.Windows.Media.PolyLineSegment)foreach(var q in ((System.Windows.Media.PolyLineSegment)seg).Points)add(q);
 else add(((System.Windows.Media.LineSegment)seg).Point);}
 p.AddPolygon(pts.ToArray());}return p;}
 static GraphicsPath logo=Mark();
 static Bitmap full;
 static int[] ix,wx;
 static int Mix(int a,int b,int w){
 unchecked{
 int rb=a&0xff00ff,green=a&0xff00;
 return ((rb+((((b&0xff00ff)-rb)*w)>>8))&0xff00ff)|((green+((((b&0xff00)-green)*w)>>8))&0xff00)|(-16777216);
 }}
 static unsafe void Background(Graphics g){
 int width=(int)Math.Round(800*g.Transform.Elements[0]),height=width*9/16;
 if(width<=0||height<=0)return;
 if(full==null||full.Width!=width){
 if(full!=null)full.Dispose();
 full=new Bitmap(width,height,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 ix=new int[width];wx=new int[width];
 for(int x=0;x<width;x++){int u=x*399*256/(width-1);ix[x]=Math.Min(398,u>>8);wx[x]=u-ix[x]*256;}
 }
 var data=full.LockBits(new Rectangle(0,0,width,height),System.Drawing.Imaging.ImageLockMode.WriteOnly,full.PixelFormat);
 try{
 System.Threading.Tasks.Parallel.For(0,height,y=>{
 int v=y*224*256/(height-1),j=Math.Min(223,v>>8),fy=v-j*256;
 int* dst=(int*)((byte*)data.Scan0+y*data.Stride);
 int* row=stackalloc int[400];
 for(int i=0;i<400;i++)row[i]=Mix(pixels[j*400+i],pixels[j*400+400+i],fy);
 for(int x=0;x<width;x++){int a=ix[x];dst[x]=Mix(row[a],row[a+1],wx[x]);}
 });
 }finally{full.UnlockBits(data);}
 var state=g.Save();g.ResetTransform();g.CompositingMode=CompositingMode.SourceCopy;g.DrawImageUnscaled(full,0,0);g.Restore(state);
 }

 static double cx,cy,yaw,pitch,roll,zoom;
 static void Pose(Random rng,int side){
 cx=400+side*rng.Next(105,158);
 cy=225+rng.Next(-27,28);
 yaw=side*rng.Next(27,41)*Math.PI/180;
 pitch=(rng.Next(2)*2-1)*rng.Next(15,29)*Math.PI/180;
 roll=(rng.Next(2)*2-1)*rng.Next(12,26)*Math.PI/180;
 zoom=1.23+.08*rng.NextDouble();
 }
 static byte[] mask=MakeMask();
 static byte[] MakeMask(){
 var values=new byte[800*450];
 using(var b=new Bitmap(800,450)){
 using(var g=Graphics.FromImage(b)){
 g.SmoothingMode=SmoothingMode.AntiAlias;g.TranslateTransform(400,225);g.ScaleTransform(2.94f,2.94f);g.FillPath(Brushes.White,logo);}
 for(int y=0;y<450;y++)for(int x=175;x<625;x++)values[y*800+x]=b.GetPixel(x,y).A;}
 return values;}
 static GraphicsPath[] letters=new GraphicsPath[32];
 static void Stream(Graphics g,double t){
 const string chars="01/<>+*#%:={};ABCDF789";
 using(var font=new Font("Consolas",8.6f,FontStyle.Regular,GraphicsUnit.Pixel))
 using(var brush=new SolidBrush(Color.White))
 using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
 fmt.Alignment=StringAlignment.Center;fmt.LineAlignment=StringAlignment.Center;
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAlias;
 double ry=yaw+.045*Math.Sin(t*1.6),rx=pitch+.04*Math.Cos(t*1.4);
 double C=Math.Cos(roll),S=Math.Sin(roll),A=Math.Cos(ry),B=Math.Sin(ry),D=Math.Cos(rx),E=Math.Sin(rx);
 double ux=C*A,uy=S*A,uz=-B,vx=C*B*E-S*D,vy=S*B*E+C*D,vz=A*E;
 using(var basis=g.Transform){
 for(int c=0;c<80;c++){
 int x=182+c*11/2;
 double drift=t*(15+9*Math.Sin(c*18.7))+c*13;
 for(int row=0;row<50;row++){
 float y=(float)((row*9+drift)%450);
 int m=mask[(int)y*800+x];if(m==0)continue;
 double glow=.5+.5*Math.Sin(.045*y-t*4+c*.23);
 double pulse=.5+.5*Math.Cos(.072*y-t*5.4+c*5.7);
 double u=x-400,v=y-225;
 double depth=900+u*uz+v*vz;
 double scale=900*zoom/depth;
 double px=scale*(u*ux+v*vx),py=scale*(u*uy+v*vy);
 double X=cx+px,Y=cy+py;
 if(X< -10||X>810||Y< -10||Y>460)continue;
 double fade=Ease((Math.Sqrt(Sq(X-400)+Sq(Y-225))-72)/32);

 int a=(int)(m*(.14+.115*glow+.085*pulse*pulse)*fade*Ease(t/.54));
 if(a<2)continue;
 brush.Color=Color.FromArgb(a,218,232,255);
 int hash=(c*373+row*97+row*c*71+(int)(t*1.7+c*.34+row*.21)*13);
 using(var local=new Matrix((float)(scale*ux-px*uz/depth),(float)(scale*uy-py*uz/depth),(float)(scale*vx-px*vz/depth),(float)(scale*vy-py*vz/depth),(float)X,(float)Y)){
 local.Multiply(basis,MatrixOrder.Append);g.Transform=local;
  int id=hash%chars.Length;
 if(letters[id]==null){letters[id]=new GraphicsPath();letters[id].AddString(chars[id].ToString(),font.FontFamily,0,8.6f,new PointF(0,0),fmt);letters[id].Flatten(null,.15f);}
 g.FillPath(brush,letters[id]);}
 }}
 g.Transform=basis;}
 }}
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 static int[] pixels=new int[90000];
 static int[,] colors={{88,123,251,170,208,255},{103,62,220,249,151,213},{20,144,155,143,253,202},{203,76,46,255,205,129},{48,88,140,207,237,255},{152,53,95,255,168,154},{73,95,203,63,248,229},{80,112,92,228,221,148}};
 static int style,pal;
 static void Choose(){
 var rng=new Random(Guid.NewGuid().GetHashCode());
 Pose(rng,rng.Next(2)*2-1);style=rng.Next(6);pal=rng.Next(8);
 try{
 string folder=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Settings");
 System.IO.Directory.CreateDirectory(folder);
 string file=System.IO.Path.Combine(folder,"last.txt");
 if(System.IO.File.Exists(file)){
 int prev=int.Parse(System.IO.File.ReadAllText(file));
 if(prev>=0&&prev<48){style=(prev/8+1+rng.Next(5))%6;pal=(prev%8+1+rng.Next(7))%8;}}
 System.IO.File.WriteAllText(file,(style*8+pal).ToString());
 }catch(System.IO.IOException){}catch(UnauthorizedAccessException){}catch(FormatException){}catch(OverflowException){}
 }
 static double Sq(double v){return v*v;}
 static int Channel(int c,double a,double k){return 6+c*2+(int)(k*(colors[pal,c]+a*(colors[pal,c+3]-colors[pal,c]))/255);}
 static void Draw(Graphics g,double t){
 double time=t*.85;
 System.Threading.Tasks.Parallel.For(0,225,j=>{
 for(int i=0;i<400;i++){
 double x=(i-200)/225.0,y=(j-112)/225.0,r=Math.Sqrt(x*x+y*y);
 double w=time,mask=.08+.92*Ease((r-.21)*2.35),k=0;
 if(style==0){
 double u=x*.74+.38,v=y*.77-.18*x+.03*Math.Sin(7*x-time);
 double h=5*(u+v+Math.Cos(3*u+5*v+.02*time)+.02*time)+.72*Math.Sin(19*(u+v-.1*time));
 double n=.5+.5*Math.Sin(h);
 k=(.68+.32*Math.Cos(3*x-2*y-time))*(16+90*n*n+52*Math.Pow(n,12));
 }else if(style==1){
 double d=y+.19+.19*Math.Sin(3*x+w)+.06*Math.Sin(8*x-w);
 k=(130*Math.Exp(-Math.Abs(d)*(d>0?26:6))+28*Math.Exp(-8*Sq(d+.2)))*(.8+.2*Math.Sin(32*x+3*Math.Sin(7*x)+w));
 }else if(style==2){
 double d=Math.Sqrt(Sq(x+.55)+Sq(y-.59))-.76-.07*Math.Sin(w);
 double e=Math.Sqrt(Sq(x-.84)+Sq(y+.72))-.85+.08*Math.Cos(w);
 k=85*Math.Exp(-Math.Abs(d)*9)+95*Math.Exp(-Math.Abs(e)*6)+55*Math.Exp(-Math.Abs(d)*140)+45*Math.Exp(-Math.Abs(e)*100);
 }else if(style==3){
 k=155*Math.Exp(-4*Sq(x+.75-.22*Math.Sin(w))-10*Sq(y+.35*Math.Cos(w)))+135*Math.Exp(-7*Sq(x-.63)-6*Sq(y-.39*Math.Sin(w+.7)));
 }else if(style==4){
 double d=y-.32*Math.Sin(x*3+w*.65)-.15*Math.Cos(4*x-w);
 k=(32+99*Math.Pow(.5+.5*Math.Cos(180*d),6))*Math.Exp(-35*d*d)+26*Math.Exp(-6*d*d);
 }else{
 double h=Math.Atan2(y,x)*3+8*r-1.4*w;
 k=12+112*Math.Pow(.5+.5*Math.Cos(h),4)*Math.Exp(-4*Sq(r-.6));
 }
 k=Math.Min(224,mask*k*(.48+.52*Ease(t*1.5))+22*Math.Exp(-48*Sq(r-t*.54+.21)));
 double a=.5+.5*Math.Sin(4*x+2*y+.5*time);
 int grain=(int)(((i*2731+j*13171+i*j*19)^((i+j)*719))&3);
 pixels[j*400+i]=((grain+Channel(0,a,k))<<16)|((grain+Channel(1,a,k))<<8)|(grain+Channel(2,a,k));
 }});
 Background(g); g.SmoothingMode=SmoothingMode.AntiAlias;Stream(g,t);g.TranslateTransform(400,225);
 float s=.82f+.18f*Ease((t-.15)/1.15);g.ScaleTransform(s,s);
 float opacity=Ease((t-.23)/.77);
 float at=-255+280*Ease((t-.42)/1.72);
 using(var b=new LinearGradientBrush(new PointF(at,-60),new PointF(at+225,65),Color.White,Color.Gray)){
 Color lo=Color.FromArgb((int)(255*opacity),170,183,210),hi=Color.FromArgb((int)(255*opacity),255,255,255);
 b.InterpolationColors=new ColorBlend{Colors=new[]{lo,hi,lo,hi,lo},Positions=new[]{0,.3f,.48f,.7f,1}};
 g.FillPath(b,logo);}
 }
 [STAThread]static void Main(string[] args){
 SetProcessDPIAware();Application.EnableVisualStyles();
 string m=args.Length==0?"":args[0];
 if(m=="test"){using(var b=new Bitmap(1440,810))using(var g=Graphics.FromImage(b)){for(int i=0;i<180;i++){g.Clear(Color.FromArgb(10,11,13));g.ResetTransform();g.ScaleTransform(1.8f,1.8f);Pose(new Random(i),i%2*2-1);style=i%6;pal=(i/6+style)%8;Draw(g,i/60.0);if(i>=120 && i<126)b.Save("smooth"+style+".png",System.Drawing.Imaging.ImageFormat.Png);}}return;}
 Choose();Application.Run(new Splash(m));}
}








