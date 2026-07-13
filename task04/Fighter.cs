using System;
namespace task04;
public class Fighter : ISpaceship
{
    
    public int Speed {get; } = 100;
    public int FirePower{get;} = 50;
    public int Angle {get; private set;} = 0;
    public int Ammo{get; private set;} = 25;
    public int DistanceCovered {get; private set;} = 0;
    public void MoveForward()
    {
        DistanceCovered += Speed;
    }
    public void Rotate(int angle)
    {
        Angle += angle;
    }
    public void Fire()
    {
        if (Ammo > 0)
        {
            Ammo--;
        }
        
    }
}