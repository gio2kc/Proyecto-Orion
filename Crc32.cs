#region "Version"
/*
▓▓▓[Crc32.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Cálculo CRC32 (tabla polinómica). Soporta array y stream.
' Principios    : KISS, YAGNI, DRY, Modularidad Estándar 2026
'
' Version Mayor : 1
' Version Menor : 0
' Parche        : 2
'
' Autor         : Giovanny Caldera
' Licencia      : Licencia Original "2026"
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.0.2]▓▓▓▓▓▓▓▓▓
*/
#endregion

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace OrionDuplicateInspector.Helpers;

public sealed class Crc32
{
    #region "Constantes"

    private const int DefaultBufferSize = 81920;

    private static readonly uint[] Table = CreateTable();

    #endregion

    #region "Métodos Públicos"

    /// <summary>
    /// Calcula CRC32 desde un array completo.
    /// Conservado por compatibilidad; preferir <see cref="ComputeAsync"/>.
    /// </summary>
    public uint Compute(byte[] bytes)
    {
        uint crc = 0xFFFFFFFF;

        foreach (byte value in bytes)
        {
            uint index = (crc ^ value) & 0xFF;

            crc =
                (crc >> 8) ^
                Table[index];
        }

        return ~crc;
    }

    /// <summary>
    /// Calcula CRC32 leyendo un stream por bloques.
    /// Evita cargar el archivo completo en memoria.
    /// </summary>
    public async Task<uint> ComputeAsync(
        Stream stream,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        uint crc = 0xFFFFFFFF;

        byte[] buffer = new byte[DefaultBufferSize];

        int bytesRead;

        while ((bytesRead =
            await stream.ReadAsync(
                buffer.AsMemory(0, buffer.Length),
                cancellationToken)
            .ConfigureAwait(false)) > 0)
        {
            for (int i = 0; i < bytesRead; i++)
            {
                uint index = (crc ^ buffer[i]) & 0xFF;

                crc =
                    (crc >> 8) ^
                    Table[index];
            }
        }

        return ~crc;
    }

    #endregion

    #region "Métodos Privados"

    private static uint[] CreateTable()
    {
        const uint polynomial = 0xEDB88320;

        uint[] table = new uint[256];

        for (uint i = 0; i < table.Length; i++)
        {
            uint value = i;

            for (int j = 0; j < 8; j++)
            {
                value =
                    (value & 1) == 1
                    ? (value >> 1) ^ polynomial
                    : value >> 1;
            }

            table[i] = value;
        }

        return table;
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' NOTA DE INICIO DEL LOG
'     - Implementación original CRC32 con tabla de 256 entradas.
'
'▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 01 (v1.0.1): Soporte streaming
'     - Se agrega ComputeAsync(Stream, CancellationToken).
'
' - Iteración 02 (v1.0.2): Usings explícitos
'     - Agregados: System, System.IO, System.Threading, System.Threading.Tasks.
'     - Corrige CS0246 'Stream', 'CancellationToken', 'Task' no encontrados.
'
'   Flujo con [Crc32.ComputeAsync]:
'     ComputeAsync(stream)
'        ├─ ReadAsync(buffer)
'        ├─ por cada byte: crc = (crc >> 8) ^ Table[index]
'        └─ Return ~crc
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion