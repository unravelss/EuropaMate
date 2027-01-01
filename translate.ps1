# Localize C# literals at build time. Keep control flow and identifiers intact.
function Export-EnglishSources {
 $dict=[Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
 foreach($line in Get-Content src/en.tsv){
  $pair=$line.Split([char]9)
  if($pair.Count -ne 2 -or !$pair[1]){throw "Bad translation $line"}
  $dict.Add($pair[0],$pair[1])
 }
 $target='bin/translated'
 New-Item -ItemType Directory $target -Force|Out-Null
 foreach($file in Get-ChildItem src/*.cs){
  $s=[IO.File]::ReadAllText($file.FullName)
  if($file.BaseName -ne 'Install'){
   $tree=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($s)
   $out=[Text.StringBuilder]::new()
   $start=0
   foreach($tok in $tree.GetRoot().DescendantTokens()){
    if($tok.RawKind -ne [int][Microsoft.CodeAnalysis.CSharp.SyntaxKind]::StringLiteralToken -or $tok.ValueText -notmatch '\p{IsCJKUnifiedIdeographs}'){continue}
    $v=$tok.ValueText
    $key=$v.Trim().Replace([char]13,'~').Replace([char]10,'^')
    if(!$dict.ContainsKey($key)){throw "Missing English in $file : $key"}
    $word=$dict[$key].Replace('~',[string][char]13).Replace('^',[string][char]10)
    if($v.Contains("~")){$word=$dict[$key]};$new=$v.Replace($v.Trim(),$word)
    $null=$out.Append($s,$start,$tok.SpanStart-$start).Append([Microsoft.CodeAnalysis.CSharp.SymbolDisplay]::FormatLiteral($new,$true))
    $start=$tok.Span.End
   }
   $s=$out.Append($s.Substring($start)).ToString().Replace("Split('。')","Split('.')").Replace('。','.').Replace('，',',').Replace('、',',')
   if($file.BaseName -eq 'Field12'){
    $s=$s.Replace('string Mission12(string s){','string Mission12(string s){s=System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(s.ToLowerInvariant());').Replace('s.Contains("Cargo")','s.Contains("Cargo")||s.Contains("Transport")')
   }
   if($file.BaseName -eq 'Mods10'){$s=$s.Replace('lang.Contains("simplifiedchinese")||lang.Contains("chinesesimplified")||lang.Contains("zhcn")||lang.Contains("English")','lang.Contains("english")')}
  }
  [IO.File]::WriteAllText("$pwd/$target/$($file.Name)",$s,[Text.UTF8Encoding]::new($true))
 }
}


