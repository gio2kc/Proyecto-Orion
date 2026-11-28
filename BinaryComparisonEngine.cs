#region "Version"
/*
▓▓▓[BinaryComparisonEngine.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Motor binario. Hash real (SHA256) + comparación byte a byte.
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
using System.Security.Cryptography;
using System.Threading.Tasks;

using OrionDuplicateInspector.Contracts;

namespace OrionDuplicateInspector.Comparison;

/// <summary>
/// Motor de comparación binaria.
/// <para>
/// Nota: el nombre "Binary" es histórico. Para cumplir el contrato
/// <see cref="IComparisonEngine"/>, <see cref="CalculateHashAsync"/>
/// delega en SHA256 real. <see cref="CompareFilesAsync"/> se ofrece
/// además para verificación byte a byte cuando se requiera exactitud
/// sin depender del hash.
/// </para>
/// </summary>
public sealed class BinaryComparisonEngine : IComparisonEngine
{
    #region "Constantes"

    private const int ComparisonBufferSize = 81920;

    #endregion

    #region "Propiedades"

    public string Name => "BINARY";

    #endregion

    #region "Métodos Públicos"

    /// <summary>
    /// Calcula un hash real (SHA256) del archivo.
    /// Reemplaza la implementación previa que devolvía "BIN:{size}".
    /// </summary>
    public async Task<string> CalculateHashAsync(string filePath)
    {
        await using FileStream stream =
            File.OpenRead(filePath);

        byte[] hash =
            await SHA256.HashDataAsync(stream);

        return Convert.ToHexString(hash);
    }

    #endregion

    #region "Métodos Públicos Especiales"

    /// <summary>
    /// Compara dos archivos byte a byte, sin cargarlos completos en memoria.
    /// </summary>
    public async Task<bool> CompareFilesAsync(
        string fileA,
        string fileB)
    {
        await using FileStream streamA =
            File.OpenRead(fileA);

        await using FileStream streamB =
            File.OpenRead(fileB);

        if (streamA.Length != streamB.Length)
        {
            return false;
        }

        byte[] bufferA = new byte[ComparisonBufferSize];
        byte[] bufferB = new byte[ComparisonBufferSize];

        while (true)
        {
            int readA =
                await streamA.ReadAsync(bufferA);

            int readB =
                await streamB.ReadAsync(bufferB);

            if (readA != readB)
            {
                return false;
            }

            if (readA == 0)
            {
                break;
            }

            for (int i = 0; i < readA; i++)
            {
                if (bufferA[i] != bufferB[i])
                {
                    return false;
                }
            }
        }

        return true;
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' NOTA DE INICIO DEL LOG
'     - CalculateHashAsync devolvía "BIN:{Length}" (no era hash).
'     - CompareFilesAsync existía pero no se invocaba desde ningún sitio.
'
'▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 01 (v1.0.1): Hash real SHA256.
'
' - Iteración 02 (v1.0.2): Usings explícitos
'     - Agregados: System, System.IO, System.Threading.Tasks.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion