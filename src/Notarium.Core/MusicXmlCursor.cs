namespace Notarium.Core;
public static class MusicXmlCursor {
 public static decimal AlignLane(decimal cursor,decimal occupied,int measure,int staff,string voice){
 if(cursor>=occupied)return cursor;
 // Permit at most one 480-PPQ source tick (64 internal units per quarter).
 if(occupied-cursor<=64m/480+0.0001m)return occupied;
 throw new InvalidDataException($"Solapamiento en compás {measure}, pentagrama {staff}, voz {voice}: {occupied-cursor:F4} unidades.");
 }
 public static decimal Move(decimal cursor,decimal duration,bool backup,decimal capacity,string measure){
 if(duration<0)throw new InvalidDataException($"Desplazamiento negativo en compás {measure}.");
 decimal next=cursor+(backup?-duration:duration);
 if(next>=0)return next;
 if(next>=-0.0001m)return 0;
 // Some exporters round tuplets independently, then rewind by the nominal measure length.
 // Repair only bounded discrepancies when a rewind nearly reaches the measure origin.
 if(backup&&capacity>0&&duration>0&&duration<=capacity+0.0001m&&cursor>=duration*0.99m&&-next<=Math.Min(2.56m,capacity*0.01m))return 0;
 throw new InvalidDataException($"Desplazamiento inválido en compás {measure}: posición {cursor:F4}, retroceso {duration:F4}.");
 }
}
