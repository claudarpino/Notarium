namespace Notarium.Core;
// Multiple independent voices can share a MIDI channel and pitch.
// Only the first start and final release should reach the synthesizer.
public sealed class MidiGate {
 readonly Dictionary<(int Channel,int Pitch),int> counts=new();
 public bool Start(int channel,int pitch){var key=(channel,pitch);int count=counts.GetValueOrDefault(key);counts[key]=count+1;return count==0;}
 public bool End(int channel,int pitch){var key=(channel,pitch);int count=counts.GetValueOrDefault(key);if(count==0)return false;if(count==1){counts.Remove(key);return true;}counts[key]=count-1;return false;}
 public IEnumerable<(int Channel,int Pitch)> Active=>counts.Keys;
}
