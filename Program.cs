using System;


static class Wrap
{
    public static decimal Latitude(decimal lat)
    {
        while (lat > 90m) lat -= 180m;
        while (lat < -90m) lat += 180m;
        return lat;
    }


    public static decimal Longitude(decimal lon)
    {
        while (lon > 180m) lon -= 360m;
        while (lon < -180m) lon += 360m;
        return lon;
    }
}


public readonly record struct LocationDec(decimal Latitude, decimal Longitude)
{
    public LocationDec MoveNorth(decimal distance)
        => this with { Latitude = Wrap.Latitude(Latitude + distance) };

    public LocationDec MoveSouth(decimal distance)
        => this with { Latitude = Wrap.Latitude(Latitude - distance) };

    public LocationDec MoveEast(decimal distance)
        => this with { Longitude = Wrap.Longitude(Longitude + distance) };

    public LocationDec MoveWest(decimal distance)
        => this with { Longitude = Wrap.Longitude(Longitude - distance) };


    public static void MoveNorthRef(ref LocationDec loc, decimal distance)
        => loc = loc with { Latitude = Wrap.Latitude(loc.Latitude + distance) };

    public static void MoveEastRef(ref LocationDec loc, decimal distance)
        => loc = loc with { Longitude = Wrap.Longitude(loc.Longitude + distance) };

    public override string ToString() => $"Lat={Latitude}, Lon={Longitude}";
}


public struct LocationStruct
{
    public decimal Latitude;
    public decimal Longitude;

    public LocationStruct(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

   
    public void MoveNorthInPlace(decimal distance)
    {
        Latitude = Wrap.Latitude(Latitude + distance);
    }

    public void MoveEastInPlace(decimal distance)
    {
        Longitude = Wrap.Longitude(Longitude + distance);
    }

    public static void AttemptMutateByValue(LocationStruct loc, decimal addLat)
    {
        
        loc.Latitude += addLat;
    }

    public static void MutateByRef(ref LocationStruct loc, decimal addLat)
    {
        loc.Latitude = Wrap.Latitude(loc.Latitude + addLat);
    }

    public override string ToString() => $"Lat={Latitude}, Lon={Longitude}";
}


public class LocationRecordClass
{
   
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public LocationRecordClass(decimal latitude, decimal longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    
    public LocationRecordClass MoveNorthReturn(decimal distance)
        => new LocationRecordClass(Wrap.Latitude(Latitude + distance), Longitude);

    
    public void MoveNorthInPlace(decimal distance)
        => Latitude = Wrap.Latitude(Latitude + distance);

    public override string ToString() => $"Lat={Latitude}, Lon={Longitude}";
}


class Program
{
    static void Main()
    {
        

        
        var r = new LocationDec(85m, 170m);
        Console.WriteLine("record struct (LocationDec) - sem mutação (retorno):");
        Console.WriteLine($"  Inicial: {r}");
        var rMoved = r.MoveNorth(10m);
        Console.WriteLine($"  MoveNorth(10) retorna: {rMoved}  (esperado Lat = -85)");
        Console.WriteLine($"  Após chamada, variável original permanece: {r}\n");

        
        var rRef = new LocationDec(88m, 179m);
        Console.WriteLine("record struct (LocationDec) - usando ref para alterar a variável:");
        Console.WriteLine($"  Inicial: {rRef}");
        LocationDec.MoveNorthRef(ref rRef, 5m); 
        LocationDec.MoveEastRef(ref rRef, 5m);  
        Console.WriteLine($"  Após MoveNorthRef(5) e MoveEastRef(5): {rRef}  (esperado Lat=-87, Lon=-176)\n");

        
        var s = new LocationStruct(10m, 20m);
        Console.WriteLine("struct (LocationStruct) - mutação in-place vs passagem por valor:");
        Console.WriteLine($"  Inicial: {s}");
        LocationStruct.AttemptMutateByValue(s, 50m);
        Console.WriteLine($"  Após AttemptMutateByValue(s,50): {s}  (sem alteração esperada)");
        LocationStruct.MutateByRef(ref s, 50m); 
        Console.WriteLine($"  Após MutateByRef(ref s,50): {s}  (alteração aplicada)\n");

        
        var c = new LocationRecordClass(85m, 170m);
        Console.WriteLine("record class (LocationRecordClass) - referência (return vs in-place):");
        Console.WriteLine($"  Inicial: {c}");
        var cReturned = c.MoveNorthReturn(10m); 
        Console.WriteLine($"  MoveNorthReturn(10) retornou: {cReturned}  (esperado Lat=-85)");
        Console.WriteLine($"  Após MoveNorthReturn, original: {c}");
    
        c.MoveNorthInPlace(10m);
        Console.WriteLine($"  Após MoveNorthInPlace(10), original: {c}  (esperado Lat=-85)\n");

        Console.WriteLine("Demonstrações concluídas. Pressione Enter para sair.");
        Console.ReadLine();
    }
}


