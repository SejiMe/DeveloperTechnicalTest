using System;

namespace api.infrastructure.persistence;

public class BrewedCoffee : IBrewedCoffee
{
    int _brewedCoffee = 0;

    public BrewedCoffee()
    {
        
    }

    public void BrewCoffee()
    {
        _brewedCoffee++;
    }
    
    public int GetBrewedCoffee() => _brewedCoffee;
}
