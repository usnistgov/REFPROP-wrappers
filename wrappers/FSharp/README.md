# F# wrapper for REFPROP

This directory contains an F# wrapper for the Windows 64-bit REFPROP library, `REFPRP64.dll`. The calling style follows the C# wrapper in `wrappers/Csharp/IRefProp/IRefProp64.cs`:

- the native library is the 64-bit `REFPRP64.dll`
- Fortran integers are 64-bit `int64` values, matching C# `long`
- character arguments use ANSI strings, and output strings use the same by-reference marshalling as the C# `VBByRefStr` parameters
- each character argument has an explicit length passed by reference after the other arguments, as in the C# declarations
- composition arrays follow the C# examples and contain 20 elements

The C# wrapper hard-codes `C:\Program Files (x86)\REFPROP\REFPRP64.dll`. This F# wrapper loads the library from a path supplied by the caller, including a path to `REFPRP64.DLL`.

REFPROP itself is a licensed NIST product. This wrapper does not include the REFPROP library or the fluid files.

## What the wrapper exposes

`NIST.REFPROP.RefProp` provides the same 13 routines as `IRefProp64`:

- `SETPATHdll`
- `SETUPdll`
- `TPFLSHdll`
- `SETMIXdll`
- `SATTdll`
- `SATSPLNdll`
- `QMASSdll`
- `THERMdll`
- `TRNPRPdll`
- `CRITPdll`
- `SATPdll`
- `WMOLdll`
- `INFOdll`

It also provides `load`, `unload`, `isLoaded`, and `loadedLibraryPath`.

The public functions keep the C# argument lists. Outputs are passed by reference and updated by the call.

The C# examples prepare strings before calling:

- `SETPATHdll`: pad the path with spaces to 255 characters, and pass the unpadded length
- `SETUPdll`: pad the fluid-file list to 10000 characters, the mixture file to 255, and the error string to 255; `hrf` is the 3-character reference state such as `DEF`
- other error strings are 255 characters, and the matching length is passed by reference

Initialize every `int64` output to `0L` before the call, as the C# examples do with `iErr = 0`. On the REFPROP 9.1 `REFPRP64.DLL` used to check this wrapper, the native library writes a 32-bit `INTEGER` into that location. A zero-initialized `int64` then reads back as the same value C# reads from a zero-initialized `long`.

The C# examples read the REFPROP version by calling `SETUPdll` with `nComps = -1` and dividing `ierr` by 10000.

REFPROP keeps global state and is not thread-safe. Use one process for each concurrent REFPROP instance.

## Requirements

- .NET 8 SDK, including the F# compiler
- 64-bit Windows, because `REFPRP64.dll` is a Windows library
- `REFPRP64.dll` from a REFPROP installation
- the matching `FLUIDS` and `MIXTURES` files from that installation

`REFPRP64.dll` depends on the Microsoft Visual C++ 2008 runtime (`MSVCR90.dll`).

## Build

From this directory:

```bash
dotnet build RefProp.FSharp.sln -c Release
```

The library project is `src/RefProp.FSharp/RefProp.FSharp.fsproj`.

## Use

```fsharp
open System
open NIST.REFPROP

RefProp.load @"C:\Program Files (x86)\REFPROP\REFPRP64.dll"

let pad (text: string) length =
    text + String(' ', length - text.Length)

let fluids = @"C:\Program Files (x86)\REFPROP\fluids"
let mutable pathLen = int64 fluids.Length
RefProp.SETPATHdll(pad fluids 255, &pathLen)

let mutable nComps = 1L
let mutable hfld = pad "WATER.FLD" 10000
let mutable hfmix = pad "HMX.BNC" 255
let mutable hrf = "DEF"
let mutable ierr = 0L
let mutable herr = String(' ', 255)
let mutable hfldLen = 10000L
let mutable hfmixLen = 255L
let mutable hrfLen = 3L
let mutable herrLen = 255L
RefProp.SETUPdll(&nComps, &hfld, &hfmix, &hrf, &ierr, &herr, &hfldLen, &hfmixLen, &hrfLen, &herrLen)
if ierr <> 0L then
    failwith herr

let x = Array.zeroCreate<float> 20
x[0] <- 1.0
let mutable t = 300.0
let mutable p = 1000.0
let mutable d = 0.0
let mutable dl = 0.0
let mutable dv = 0.0
let xliq = Array.zeroCreate<float> 20
let xvap = Array.zeroCreate<float> 20
let mutable q = 0.0
let mutable ee = 0.0
let mutable h = 0.0
let mutable ss = 0.0
let mutable cv = 0.0
let mutable cp = 0.0
let mutable w = 0.0
ierr <- 0L
herr <- String(' ', 255)
herrLen <- 255L
RefProp.TPFLSHdll(&t, &p, x, &d, &dl, &dv, xliq, xvap, &q, &ee, &h, &ss, &cv, &cp, &w, &ierr, &herr, &herrLen)
printfn "D = %g mol/L, ierr = %d, %s" d ierr herr
```

`load` accepts either the DLL file or a directory that contains `REFPRP64.dll` or `REFPRP64.DLL`.

Fluid-file names depend on the installed REFPROP version. The C# examples use names such as `methane` and `R125.FLD`. Use the names that exist in the `FLUIDS` directory of the DLL you load.

## Tests

The test project uses MSTest. There is one comparison test for every wrapped REFPROP function. Each test:

1. Calls the native `REFPRP64` export directly, with the C# 64-bit argument list.
2. Calls the F# wrapper with the same inputs.
3. Asserts that the results match.

Integer and string results must match exactly. Floating-point results match when the absolute difference is at most `1e-10`, or the relative difference is at most `1e-10`. The tolerance is there because some REFPROP iterations keep an internal guess, so two identical calls in one process can differ in the last digits. The tests do not assert published property values.

`SETPATHdll` returns no property value. Its test calls the native path routine and the wrapper path routine with the same path, then compares the length output and a subsequent native `SETUPdll` version query.

Run the tests on 64-bit Windows after the native library is available:

```bash
set REFPROP_DLL=C:\path\to\REFPRP64.DLL
set RPPREFIX=C:\path\to\REFPROP
dotnet test RefProp.FSharp.sln -c Release
```

`REFPROP_DLL` may also point at a directory. If it is unset, the tests look under `RPPREFIX`, then `REFPROP_PATH`, then the default C# install directories.

When the native library cannot be loaded, each comparison test reports inconclusive and does not substitute invented REFPROP results. The coverage test, which checks that every wrapped function has a comparison test, still runs.

A Linux .NET process cannot load `REFPRP64.DLL`. The comparison tests need Windows, or a Windows .NET runtime running under Wine.

## Differences from the other wrappers

- The Python, MATLAB, and LabWindows wrappers use 32-bit integers and cover a larger export list, including the REFPROP 10 routines.
- This F# wrapper stays with the C# 64-bit routine set and the C# `long` argument style, because that is the interface requested for `REFPRP64.dll`.
