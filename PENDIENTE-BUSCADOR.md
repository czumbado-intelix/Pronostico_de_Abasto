# Pendiente: buscador por módulo + MSI

Nota de traspaso para continuar el trabajo con otro agente (Antigravity / Opus 5.5).
Última actualización: 2026-10-13 10:45, correcciones aplicadas; corriendo segunda revisión (verificación de cada arreglo).

## Contexto

- Solución: `PronosticosAbasto.slnx` (WinUI 3 / .NET 8). Proyecto de lógica: `PronosticosAbasto.Core`. Pruebas: `PronosticosAbasto.Core.Tests`.
- **Hay mucho trabajo SIN COMMITEAR de otro agente (Codex)** en ~48 archivos. No lo descartes ni hagas `git checkout`/`git stash`. El buscador se construyó encima.
- Respaldo del estado previo al buscador (por si hay que comparar): carpeta scratchpad de la sesión de Claude Code, archivos `pre-search-working-tree.patch` y `pre-search-untracked.tgz`.

## Qué se hizo

Buscador nuevo e igual en Traslados, Expediciones, Tránsito y Comparativa (que no tenía).

- `PronosticosAbasto.Core/Tables/SearchQuery.cs`: interpreta la consulta. Sin mayúsculas ni tildes; varias palabras = todas, en cualquier orden; coma/; /salto de línea/tab/| = alternativas (la coma decimal "2,5" NO separa); lista de códigos pegada = alternativas, comparadas como palabra completa; se prueba primero la lectura "todas las palabras" (p. ej. expedición + artículo).
- `PronosticosAbasto.Core/Tables/SearchIndex.cs`: cachea el texto normalizado de cada fila y busca en una sola pasada (filas + cuáles alternativas no encontraron nada).
- `PronosticosAbasto.Core/Tables/TableView.cs`: no evalúa columnas sin filtro activo.
- App: `ViewModels/SearchDebouncer.cs` (espera 220 ms), `ViewModels/MainPageViewModel.Search.cs`, `ViewModels/SearchResultSummary.cs`, `Controls/ModuleSearchBox.xaml(.cs)`; cambios en `MainPageViewModel.cs`, `MainPage.xaml(.cs)` (Ctrl+F), `ColumnFilters.cs`.
- MSI generado: `dist/installer/PronosticosAbastoSetup.msi` (versión ANTERIOR a las correcciones de la revisión; hay que regenerarlo). El MSI viejo del 5-oct quedó como `PronosticosAbastoSetup-2026-10-05.msi`.

## Revisión adversarial: 23 hallazgos confirmados → estado

- [x] Editar comentario en Comparativa con búsqueda activa perdía el foco en cada tecla.
- [x] "Borrar comentarios" dejaba texto viejo en el índice de búsqueda.
- [x] Las listas de filtros Excel quedaban recortadas tras cambiar cantidad/pallets con búsqueda activa.
- [x] Encabezado de Comparativa desbordaba en 1366 px (buscador movido a su propia línea).
- [x] Coma decimal ("2,5") partía la búsqueda.
- [x] Códigos pegados encontraban por pedazo (fechas, otros códigos) → ahora palabra completa.
- [x] Códigos alfanuméricos y "expedición + artículo" mal interpretados.
- [x] Caracteres invisibles (Teams/Outlook) rompían la búsqueda.
- [x] Se indexaban fechas/cantidades de pallets → ahora solo identificadores (pallet, zona, ubicación).
- [x] Comparativa indexaba el comentario automático oculto.
- [x] Resumen de búsqueda quedaba viejo al vaciarse los datos.
- [x] "Confirmar visible"/exportar actuaban antes de aplicar la búsqueda pendiente.
- [x] Portapapeles ocupado mostraba el diálogo de error general.
- [x] Insignia dentro de la caja tapaba el texto (ahora corta, "18/20", y padding según foco).
- [x] Restaurar codificación sin BOM en `TableView.cs`, `IColumnValueFilter.cs`, `TableViewTests.cs`, `ColumnFilters.cs` (se agregó BOM sin querer).
- [x] Pruebas nuevas en `PronosticosAbasto.Core.Tests/Tables/SearchReviewFixesTests.cs` (209 pruebas en verde) para cada corrección del Core (coma decimal, palabra completa, lectura "todas las palabras", caracteres invisibles, números cortos descartados, `InvalidateAll`, búsqueda de una pasada con listas grandes).
- [x] Compilar app (0 advertencias) + correr pruebas. - [ ] Correr la app y verificar que arranca sin `crash.log`.
- [x] Regenerar el MSI: `powershell -ExecutionPolicy Bypass -File tools\Create-WindowsInstaller.ps1` (cierra la app si está abierta).
- [x] Documentar el buscador en `DESIGN.md` / `README.md` (en curso).
- [x] Revisar el resultado de la segunda revisión (workflow `verify-search-fixes`) y corregir lo que confirme.
- [ ] (Opcional, preguntar al usuario) commitear y subir a GitHub; ojo: mezcla trabajo de Codex sin commitear.

## Cómo verificar

```bash
dotnet test PronosticosAbasto.Core.Tests/PronosticosAbasto.Core.Tests.csproj
dotnet build PronosticosAbasto/PronosticosAbasto.csproj -c Debug
```
