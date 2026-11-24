using UI.Dto;
using UI.Dto.Interfaces;
using UI.Providers.Interfaces;

namespace UI.Providers;

/// <summary>Simula as métricas do computador com variações graduais.</summary>
public sealed class SystemMessageProvider : IMessageProvider
{
    private readonly Random _random = new();

    private int _cpu = 35;
    private int _cpuTemp = 48;
    private int _ram = 55;
    private int _disk = 8;

    public IMessage CreateMessage()
    {
        // CPU: variação gradual de utilização.
        _cpu = Math.Clamp(_cpu + _random.Next(-8, 9), 5, 95);
        _cpuTemp = FollowTemperature(_cpuTemp, target: 35 + _cpu / 2, min: 35, max: 85);

        // RAM: pequenas variações ocasionais.
        if (_random.Next(0, 4) == 0)
            _ram = Math.Clamp(_ram + _random.Next(-2, 3), 35, 90);

        // Disco: atividade normalmente baixa, com alguns picos.
        _disk = _random.Next(0, 10) == 0
            ? _random.Next(25, 75)
            : Math.Clamp(_disk + _random.Next(-8, 6), 0, 25);

        return new SystemClientMessage(_cpu, _ram, _disk);
    }

    private int FollowTemperature(int current, int target, int min, int max) =>
        Math.Clamp(current + Math.Clamp(target - current, -2, 2), min, max);
}
