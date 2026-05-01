using System;

namespace api.common.services;

public static class IsAprilFoolDay
{
    public static bool Check(DateOnly date) => date.Month == 4 && date.Day == 1;
    
}
