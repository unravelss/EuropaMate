using System;
class CheckGame {
 static int Main(string[] args){
  string p=args.Length>0&&!String.IsNullOrWhiteSpace(args[0])?args[0]:Install.Find();
  string err=Install.Problem(p);
  if(err!=""){Console.WriteLine(err);return 1;}
  Console.OutputEncoding=new System.Text.UTF8Encoding(false);
  Console.WriteLine(p);return 0;
 }
}
