namespace RefProp.FSharp.Tests

open System
open System.IO
open System.Runtime.InteropServices
open Microsoft.VisualStudio.TestTools.UnitTesting
open NIST.REFPROP

/// Locates REFPRP64 and restores the same fluid setup before each comparison.
module LibrarySetup =
    let temperature = 300.0
    let pressure = 1000.0

    let composition () =
        let z = Array.zeroCreate<float> 20
        z[0] <- 1.0
        z

    let pad (text: string) (length: int) =
        if text.Length >= length then text.Substring(0, length)
        else text + String(' ', length - text.Length)

    let mutable libraryPath = ""
    let mutable fluidDirectory = ""
    let mutable fluidFile = "WATER.FLD"
    let mutable unavailableReason = "REFPRP64 was not found."
    let mutable ready = false

    let private candidateFiles () =
        let explicitFile = Environment.GetEnvironmentVariable "REFPROP_DLL"
        let roots =
            [ Environment.GetEnvironmentVariable "RPPREFIX"
              Environment.GetEnvironmentVariable "REFPROP_PATH"
              @"C:\Program Files (x86)\REFPROP"
              @"C:\Program Files\REFPROP" ]
            |> List.filter (fun value -> not (String.IsNullOrWhiteSpace value))
        seq {
            if not (String.IsNullOrWhiteSpace explicitFile) then
                yield explicitFile
            for root in roots do
                if File.Exists root then
                    yield root
                elif Directory.Exists root then
                    yield Path.Combine(root, "REFPRP64.dll")
                    yield Path.Combine(root, "REFPRP64.DLL")
        }

    let resetFluid () =
        let mutable size = int64 fluidDirectory.Length
        NativeDirect.SETPATHdll(pad fluidDirectory 255, &size)
        let mutable nComps = 1L
        let mutable hfld = pad fluidFile 10000
        let mutable hfmix = pad "HMX.BNC" 255
        let mutable hrf = "DEF"
        let mutable ierr = 0L
        let mutable herr = String(' ', 255)
        let mutable hfldLen = 10000L
        let mutable hfmixLen = 255L
        let mutable hrfLen = 3L
        let mutable herrLen = 255L
        NativeDirect.SETUPdll(&nComps, &hfld, &hfmix, &hrf, &ierr, &herr, &hfldLen, &hfmixLen, &hrfLen, &herrLen)

    let initialize () =
        ready <- false
        if not (RuntimeInformation.IsOSPlatform OSPlatform.Windows) then
            unavailableReason <-
                "REFPRP64.DLL is a Windows library. This process is not Windows, so the native comparison tests cannot load it. Run the tests on 64-bit Windows, or under Wine with a Windows .NET runtime."
        else
            match candidateFiles () |> Seq.tryFind File.Exists with
            | None ->
                unavailableReason <-
                    "REFPRP64.dll was not found. Set REFPROP_DLL to the library file, or set RPPREFIX to the REFPROP installation directory. See wrappers/FSharp/README.md."
            | Some path ->
                libraryPath <- Path.GetFullPath path
                let configuredRoot = Environment.GetEnvironmentVariable "RPPREFIX"
                fluidDirectory <-
                    if not (String.IsNullOrWhiteSpace configuredRoot) && Directory.Exists configuredRoot then
                        configuredRoot
                    else
                        Path.GetDirectoryName libraryPath
                try
                    NativeDirect.load libraryPath
                    RefProp.load libraryPath
                    resetFluid ()
                    ready <- true
                with ex ->
                    unavailableReason <- $"REFPRP64 at '{libraryPath}' could not be loaded: {ex.Message}"

    let requireNativeComparison () =
        if not ready then
            Assert.Inconclusive unavailableReason
        else
            resetFluid ()
