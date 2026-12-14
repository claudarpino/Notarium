namespace Notarium.Core;
public static class MusicXmlCursor {
 public static decimal Move(decimal cursor,decimal duration,bool backup,decimal capacity,string measure){
 if(duration<0)throw new InvalidDataException($"Desplazamiento negativo en compás {measure}.");
 decimal next=cursor+(backup?-duration:duration);
 if(next>=0)return next;
 if(next>=-0.0001m)return 0;
 // Some exporters round tuplets independently, then rewind by the nominal measure length.
 // Only repair small discrepancies on full-measure rewinds, never arbitrary negative offsets.
 if(backup&&capacity>0&&Math.Abs(duration-capacity)<=0.0001m&&cursor>=capacity*0.99m&&cursor<=capacity)return 0;
 throw new InvalidDataException($"Desplazamiento inválido en compás {measure}: posición {cursor:F4}, retroceso {duration:F4}.");
 }
}
