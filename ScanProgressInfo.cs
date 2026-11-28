#region Version
/*
▓▓▓[ScanProgressInfo.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Archivo neutralizado. Su contenido era un DUPLICADO
'                 accidental de la clase ScanProgressService (CS0101).
' Principios    : KISS, YAGNI, DRY, Modularidad Estándar 2026
'
' Version Mayor : 1
' Version Menor : 0
' Parche        : 1
'
' Autor         : Giovanny Caldera
' Licencia      : Licencia Original "2026"
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.0.1]▓▓▓▓▓▓▓▓▓
*/
#endregion

/*
 * NOTA DE CORRECCIÓN (v1.0.1)
 * ---------------------------------------------------------------
 * Este archivo contenía una copia literal de la clase
 * `ScanProgressService` ya definida en:
 *
 *     Services/ScanProgressService.cs
 *
 * Dos clases con el mismo nombre en el mismo namespace provocaban
 * el error de compilación CS0101 (tipo duplicado).
 *
 * Política del proyecto: no eliminar archivos en desarrollo.
 * Por tanto, el contenido original se conserva a continuación
 * dentro de un bloque `#if false`. La clase canónica vive en
 * `Services/ScanProgressService.cs` y es la única que compila.
 *
 * Uso futuro sugerido: repurponer este archivo para alojar otros
 * tipos del namespace `OrionDuplicateInspector.Services`
 * (p. ej. constantes, contratos internos o utilidades) cuando se
 * requieran.
 */

#if false

using OrionDuplicateInspector.Contracts;
using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.Services;

public sealed class ScanProgressService
    : IScanProgressService
{
    #region "Eventos"

    public event Action<ScanProgressInfo>? ProgressChanged;

    #endregion

    #region "Métodos Públicos"

    public void Report(
        ScanProgressInfo progress)
    {
        ProgressChanged?.Invoke(progress);
    }

    #endregion
}

#endif

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' NOTA DE INICIO DEL LOG
'     - Archivo creado por error de copia/pegado.
'     - Contenía la clase ScanProgressService, duplicando
'       Services/ScanProgressService.cs.
'
'▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 01 (v1.0.1): Neutralización
'     - Contenido original envuelto en #if false.
'     - Se agrega nota explicativa.
'     - Resuelve CS0101 sin eliminar el archivo.
'
'   Flujo con [ScanProgressInfo.cs]:
'     (ninguno: bloque inactivo)
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion