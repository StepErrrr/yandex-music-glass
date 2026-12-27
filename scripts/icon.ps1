Add-Type -AssemblyName System.Drawing
$root=Join-Path $PSScriptRoot ../assets
$sizes=16,24,32,48,64,128,256
$out=[IO.BinaryWriter]::new([IO.File]::Create("$root/glass.ico"))
$out.Write([int16]0);$out.Write([int16]1);$out.Write([int16]$sizes.Count)
$offset=6+16*$sizes.Count
$data=@()
foreach($s in $sizes){
 $img=[Drawing.Bitmap]::new($s,$s)
 $g=[Drawing.Graphics]::FromImage($img)
 $g.SmoothingMode='AntiAlias';$g.ScaleTransform($s/256,$s/256)
 $path=[Drawing.Drawing2D.GraphicsPath]::new()
 $path.AddArc(6,43,170,170,90,180);$path.AddArc(80,43,170,170,270,180);$path.CloseFigure()
 $grad=[Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Rectangle]::new(0,40,256,180),[Drawing.Color]::Aquamarine,[Drawing.Color]::MediumPurple,40)
 $g.FillPath($grad,$path)
 $g.DrawPath([Drawing.Pen]::new([Drawing.Color]::Lavender,5),$path)
 $pen=[Drawing.Pen]::new([Drawing.Color]::FromArgb(22,20,47),17)
 $pen.StartCap='Round';$pen.EndCap='Round'
 $x=56
 foreach($h in 9,32,54,24,12){$g.DrawLine($pen,$x,(128-$h),$x,(128+$h));$x+=36}
 $ms=[IO.MemoryStream]::new();$img.Save($ms,[Drawing.Imaging.ImageFormat]::Png)
 $data+=,$ms.ToArray()
 $out.Write([byte]($s%256));$out.Write([byte]($s%256));$out.Write([int16]0);$out.Write([int16]1);$out.Write([int16]32)
 $out.Write([int]$ms.Length);$out.Write([int]$offset);$offset+=$ms.Length
 $g.Dispose();$img.Dispose();$pen.Dispose();$grad.Dispose();$path.Dispose();$ms.Dispose()
}
foreach($png in $data){$out.Write($png)}
$out.Dispose()
