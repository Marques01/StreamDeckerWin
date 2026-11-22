namespace UI.Services.Interfaces
{
    /// <summary>Interface para leitura de métricas do sistema.</summary>
    internal interface ISystemMetricsServices : IDisposable
    {
        /// <summary>Tamanho do histórico de métricas.</summary>
        const int HistorySize = 24;

        /// <summary>Percentual atual de uso da CPU.</summary>
        int CpuUsage { get; }

        /// <summary>Percentual atual de uso de RAM.</summary>
        int RamUsage { get; }

        /// <summary>Percentual atual de uso da GPU.</summary>
        int GpuUsage { get; }

        /// <summary>Percentual atual de uso do disco.</summary>
        int DiskUsage { get; }

        /// <summary>Histórico de uso da CPU.</summary>
        IReadOnlyList<int> CpuHistory { get; }

        /// <summary>Histórico de uso de RAM.</summary>
        IReadOnlyList<int> RamHistory { get; }

        /// <summary>Histórico de uso da GPU.</summary>
        IReadOnlyList<int> GpuHistory { get; }

        /// <summary>Atualiza todas as métricas de uma vez.</summary>
        void Update();
    }
}
