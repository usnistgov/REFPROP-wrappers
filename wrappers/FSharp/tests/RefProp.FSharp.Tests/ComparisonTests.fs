namespace RefProp.FSharp.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting
open NIST.REFPROP

/// Each test calls REFPRP64 directly and then calls the F# wrapper with the same inputs.
[<TestClass>]
[<DoNotParallelize>]
type ComparisonTests () =

    [<ClassInitialize>]
    static member Init (_: TestContext) =
        LibrarySetup.initialize ()

    [<TestMethod>]
    member _.SETPATHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let directory = LibrarySetup.fluidDirectory
        let mutable nativeLen = int64 directory.Length
        NativeDirect.SETPATHdll(LibrarySetup.pad directory 255, &nativeLen)

        let mutable wrapperLen = int64 directory.Length
        RefProp.SETPATHdll(LibrarySetup.pad directory 255, &wrapperLen)
        Compare.equal wrapperLen nativeLen

        let query () =
            let mutable nComps = -1L
            let mutable hfld = LibrarySetup.pad LibrarySetup.fluidFile 10000
            let mutable hfmix = LibrarySetup.pad "HMX.BNC" 255
            let mutable hrf = "DEF"
            let mutable ierr = 0L
            let mutable herr = String(' ', 255)
            let mutable hfldLen = 10000L
            let mutable hfmixLen = 255L
            let mutable hrfLen = 3L
            let mutable herrLen = 255L
            NativeDirect.SETUPdll(&nComps, &hfld, &hfmix, &hrf, &ierr, &herr, &hfldLen, &hfmixLen, &hrfLen, &herrLen)
            ierr, herr

        let mutable nativeSize = int64 directory.Length
        NativeDirect.SETPATHdll(LibrarySetup.pad directory 255, &nativeSize)
        let nativeQuery = query ()
        let mutable wrapperSize = int64 directory.Length
        RefProp.SETPATHdll(LibrarySetup.pad directory 255, &wrapperSize)
        let wrapperQuery = query ()
        Compare.equal wrapperQuery nativeQuery

    [<TestMethod>]
    member _.SETUPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeNc = 1L
        let mutable nativeHfld = LibrarySetup.pad LibrarySetup.fluidFile 10000
        let mutable nativeHfmix = LibrarySetup.pad "HMX.BNC" 255
        let mutable nativeHrf = "DEF"
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeHfldLen = 10000L
        let mutable nativeHfmixLen = 255L
        let mutable nativeHrfLen = 3L
        let mutable nativeHerrLen = 255L
        NativeDirect.SETUPdll(&nativeNc, &nativeHfld, &nativeHfmix, &nativeHrf, &nativeIerr, &nativeHerr, &nativeHfldLen, &nativeHfmixLen, &nativeHrfLen, &nativeHerrLen)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperNc = 1L
        let mutable wrapperHfld = LibrarySetup.pad LibrarySetup.fluidFile 10000
        let mutable wrapperHfmix = LibrarySetup.pad "HMX.BNC" 255
        let mutable wrapperHrf = "DEF"
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperHfldLen = 10000L
        let mutable wrapperHfmixLen = 255L
        let mutable wrapperHrfLen = 3L
        let mutable wrapperHerrLen = 255L
        RefProp.SETUPdll(&wrapperNc, &wrapperHfld, &wrapperHfmix, &wrapperHrf, &wrapperIerr, &wrapperHerr, &wrapperHfldLen, &wrapperHfmixLen, &wrapperHrfLen, &wrapperHerrLen)
        Compare.equal
            (wrapperNc, wrapperHfld, wrapperHfmix, wrapperHrf, wrapperIerr, wrapperHerr, wrapperHfldLen, wrapperHfmixLen, wrapperHrfLen, wrapperHerrLen)
            (nativeNc, nativeHfld, nativeHfmix, nativeHrf, nativeIerr, nativeHerr, nativeHfldLen, nativeHfmixLen, nativeHrfLen, nativeHerrLen)

    [<TestMethod>]
    member _.TPFLSHdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeT = LibrarySetup.temperature
        let mutable nativeP = LibrarySetup.pressure
        let nativeX = LibrarySetup.composition ()
        let mutable nativeD = 0.0
        let mutable nativeDl = 0.0
        let mutable nativeDv = 0.0
        let nativeXliq = Array.zeroCreate<float> 20
        let nativeXvap = Array.zeroCreate<float> 20
        let mutable nativeQ = 0.0
        let mutable nativeE = 0.0
        let mutable nativeH = 0.0
        let mutable nativeS = 0.0
        let mutable nativeCv = 0.0
        let mutable nativeCp = 0.0
        let mutable nativeW = 0.0
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeLn = 255L
        NativeDirect.TPFLSHdll(&nativeT, &nativeP, nativeX, &nativeD, &nativeDl, &nativeDv, nativeXliq, nativeXvap, &nativeQ, &nativeE, &nativeH, &nativeS, &nativeCv, &nativeCp, &nativeW, &nativeIerr, &nativeHerr, &nativeLn)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperT = LibrarySetup.temperature
        let mutable wrapperP = LibrarySetup.pressure
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperD = 0.0
        let mutable wrapperDl = 0.0
        let mutable wrapperDv = 0.0
        let wrapperXliq = Array.zeroCreate<float> 20
        let wrapperXvap = Array.zeroCreate<float> 20
        let mutable wrapperQ = 0.0
        let mutable wrapperE = 0.0
        let mutable wrapperH = 0.0
        let mutable wrapperS = 0.0
        let mutable wrapperCv = 0.0
        let mutable wrapperCp = 0.0
        let mutable wrapperW = 0.0
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperLn = 255L
        RefProp.TPFLSHdll(&wrapperT, &wrapperP, wrapperX, &wrapperD, &wrapperDl, &wrapperDv, wrapperXliq, wrapperXvap, &wrapperQ, &wrapperE, &wrapperH, &wrapperS, &wrapperCv, &wrapperCp, &wrapperW, &wrapperIerr, &wrapperHerr, &wrapperLn)
        Compare.equal wrapperD nativeD
        Compare.equal wrapperDl nativeDl
        Compare.equal wrapperDv nativeDv
        Compare.equal wrapperXliq nativeXliq
        Compare.equal wrapperXvap nativeXvap
        Compare.equal wrapperQ nativeQ
        Compare.equal wrapperE nativeE
        Compare.equal wrapperH nativeH
        Compare.equal wrapperS nativeS
        Compare.equal wrapperCv nativeCv
        Compare.equal wrapperCp nativeCp
        Compare.equal wrapperW nativeW
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.SETMIXdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeName = LibrarySetup.pad "R410A.mix" 255
        let mutable nativeHfmix = LibrarySetup.pad "HMX.BNC" 255
        let mutable nativeHrf = "DEF"
        let mutable nativeNccp = 0L
        let mutable nativeHfiles = String(' ', 10000)
        let nativeX = Array.zeroCreate<float> 20
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeL1 = 255L
        let mutable nativeL2 = 255L
        let mutable nativeL3 = 3L
        let mutable nativeL4 = 10000L
        let mutable nativeL5 = 255L
        NativeDirect.SETMIXdll(&nativeName, &nativeHfmix, &nativeHrf, &nativeNccp, &nativeHfiles, nativeX, &nativeIerr, &nativeHerr, &nativeL1, &nativeL2, &nativeL3, &nativeL4, &nativeL5)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperName = LibrarySetup.pad "R410A.mix" 255
        let mutable wrapperHfmix = LibrarySetup.pad "HMX.BNC" 255
        let mutable wrapperHrf = "DEF"
        let mutable wrapperNccp = 0L
        let mutable wrapperHfiles = String(' ', 10000)
        let wrapperX = Array.zeroCreate<float> 20
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperL1 = 255L
        let mutable wrapperL2 = 255L
        let mutable wrapperL3 = 3L
        let mutable wrapperL4 = 10000L
        let mutable wrapperL5 = 255L
        RefProp.SETMIXdll(&wrapperName, &wrapperHfmix, &wrapperHrf, &wrapperNccp, &wrapperHfiles, wrapperX, &wrapperIerr, &wrapperHerr, &wrapperL1, &wrapperL2, &wrapperL3, &wrapperL4, &wrapperL5)
        Compare.equal wrapperNccp nativeNccp
        Compare.equal wrapperHfiles nativeHfiles
        Compare.equal wrapperX nativeX
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.SATTdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeT = LibrarySetup.temperature
        let nativeX = LibrarySetup.composition ()
        let mutable nativeKph = 1L
        let mutable nativeP = 0.0
        let mutable nativeDl = 0.0
        let mutable nativeDv = 0.0
        let nativeXliq = Array.zeroCreate<float> 20
        let nativeXvap = Array.zeroCreate<float> 20
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeLen = 255L
        NativeDirect.SATTdll(&nativeT, nativeX, &nativeKph, &nativeP, &nativeDl, &nativeDv, nativeXliq, nativeXvap, &nativeIerr, &nativeHerr, &nativeLen)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperT = LibrarySetup.temperature
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperKph = 1L
        let mutable wrapperP = 0.0
        let mutable wrapperDl = 0.0
        let mutable wrapperDv = 0.0
        let wrapperXliq = Array.zeroCreate<float> 20
        let wrapperXvap = Array.zeroCreate<float> 20
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperLen = 255L
        RefProp.SATTdll(&wrapperT, wrapperX, &wrapperKph, &wrapperP, &wrapperDl, &wrapperDv, wrapperXliq, wrapperXvap, &wrapperIerr, &wrapperHerr, &wrapperLen)
        Compare.equal wrapperP nativeP
        Compare.equal wrapperDl nativeDl
        Compare.equal wrapperDv nativeDv
        Compare.equal wrapperXliq nativeXliq
        Compare.equal wrapperXvap nativeXvap
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.SATSPLNdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeX = LibrarySetup.composition ()
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeLen = 255L
        NativeDirect.SATSPLNdll(nativeX, &nativeIerr, &nativeHerr, &nativeLen)

        LibrarySetup.requireNativeComparison ()
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperLen = 255L
        RefProp.SATSPLNdll(wrapperX, &wrapperIerr, &wrapperHerr, &wrapperLen)
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.QMASSdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeQmol = 0.0
        let nativeXl = LibrarySetup.composition ()
        let nativeXv = LibrarySetup.composition ()
        let mutable nativeQkg = 0.0
        let nativeXlkg = Array.zeroCreate<float> 20
        let nativeXvkg = Array.zeroCreate<float> 20
        let mutable nativeWliq = 0.0
        let mutable nativeWvap = 0.0
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeLen = 255L
        NativeDirect.QMASSdll(&nativeQmol, nativeXl, nativeXv, &nativeQkg, nativeXlkg, nativeXvkg, &nativeWliq, &nativeWvap, &nativeIerr, &nativeHerr, &nativeLen)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperQmol = 0.0
        let wrapperXl = LibrarySetup.composition ()
        let wrapperXv = LibrarySetup.composition ()
        let mutable wrapperQkg = 0.0
        let wrapperXlkg = Array.zeroCreate<float> 20
        let wrapperXvkg = Array.zeroCreate<float> 20
        let mutable wrapperWliq = 0.0
        let mutable wrapperWvap = 0.0
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperLen = 255L
        RefProp.QMASSdll(&wrapperQmol, wrapperXl, wrapperXv, &wrapperQkg, wrapperXlkg, wrapperXvkg, &wrapperWliq, &wrapperWvap, &wrapperIerr, &wrapperHerr, &wrapperLen)
        Compare.equal wrapperQkg nativeQkg
        Compare.equal wrapperXlkg nativeXlkg
        Compare.equal wrapperXvkg nativeXvkg
        Compare.equal wrapperWliq nativeWliq
        Compare.equal wrapperWvap nativeWvap
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.THERMdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeT = LibrarySetup.temperature
        let mutable nativeDl = 1.0
        let nativeX = LibrarySetup.composition ()
        let mutable nativeP = 0.0
        let mutable nativeE = 0.0
        let mutable nativeH = 0.0
        let mutable nativeS = 0.0
        let mutable nativeCv = 0.0
        let mutable nativeCp = 0.0
        let mutable nativeW = 0.0
        let mutable nativeHjt = 0.0
        NativeDirect.THERMdll(&nativeT, &nativeDl, nativeX, &nativeP, &nativeE, &nativeH, &nativeS, &nativeCv, &nativeCp, &nativeW, &nativeHjt)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperT = LibrarySetup.temperature
        let mutable wrapperDl = 1.0
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperP = 0.0
        let mutable wrapperE = 0.0
        let mutable wrapperH = 0.0
        let mutable wrapperS = 0.0
        let mutable wrapperCv = 0.0
        let mutable wrapperCp = 0.0
        let mutable wrapperW = 0.0
        let mutable wrapperHjt = 0.0
        RefProp.THERMdll(&wrapperT, &wrapperDl, wrapperX, &wrapperP, &wrapperE, &wrapperH, &wrapperS, &wrapperCv, &wrapperCp, &wrapperW, &wrapperHjt)
        Compare.equal wrapperP nativeP
        Compare.equal wrapperE nativeE
        Compare.equal wrapperH nativeH
        Compare.equal wrapperS nativeS
        Compare.equal wrapperCv nativeCv
        Compare.equal wrapperCp nativeCp
        Compare.equal wrapperW nativeW
        Compare.equal wrapperHjt nativeHjt

    [<TestMethod>]
    member _.TRNPRPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeT = LibrarySetup.temperature
        let mutable nativeD = 1.0
        let nativeX = LibrarySetup.composition ()
        let mutable nativeEta = 0.0
        let mutable nativeTcx = 0.0
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeLen = 255L
        NativeDirect.TRNPRPdll(&nativeT, &nativeD, nativeX, &nativeEta, &nativeTcx, &nativeIerr, &nativeHerr, &nativeLen)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperT = LibrarySetup.temperature
        let mutable wrapperD = 1.0
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperEta = 0.0
        let mutable wrapperTcx = 0.0
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperLen = 255L
        RefProp.TRNPRPdll(&wrapperT, &wrapperD, wrapperX, &wrapperEta, &wrapperTcx, &wrapperIerr, &wrapperHerr, &wrapperLen)
        Compare.equal wrapperEta nativeEta
        Compare.equal wrapperTcx nativeTcx
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.CRITPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeX = LibrarySetup.composition ()
        let mutable nativeTc = 0.0
        let mutable nativePc = 0.0
        let mutable nativeDc = 0.0
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeLen = 255L
        NativeDirect.CRITPdll(nativeX, &nativeTc, &nativePc, &nativeDc, &nativeIerr, &nativeHerr, &nativeLen)

        LibrarySetup.requireNativeComparison ()
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperTc = 0.0
        let mutable wrapperPc = 0.0
        let mutable wrapperDc = 0.0
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperLen = 255L
        RefProp.CRITPdll(wrapperX, &wrapperTc, &wrapperPc, &wrapperDc, &wrapperIerr, &wrapperHerr, &wrapperLen)
        Compare.equal wrapperTc nativeTc
        Compare.equal wrapperPc nativePc
        Compare.equal wrapperDc nativeDc
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.SATPdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeP = LibrarySetup.pressure
        let nativeX = LibrarySetup.composition ()
        let mutable nativeKph = 1L
        let mutable nativeT = 0.0
        let mutable nativeDl = 0.0
        let mutable nativeDv = 0.0
        let nativeXliq = Array.zeroCreate<float> 20
        let nativeXvap = Array.zeroCreate<float> 20
        let mutable nativeIerr = 0L
        let mutable nativeHerr = String(' ', 255)
        let mutable nativeLen = 255L
        NativeDirect.SATPdll(&nativeP, nativeX, &nativeKph, &nativeT, &nativeDl, &nativeDv, nativeXliq, nativeXvap, &nativeIerr, &nativeHerr, &nativeLen)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperP = LibrarySetup.pressure
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperKph = 1L
        let mutable wrapperT = 0.0
        let mutable wrapperDl = 0.0
        let mutable wrapperDv = 0.0
        let wrapperXliq = Array.zeroCreate<float> 20
        let wrapperXvap = Array.zeroCreate<float> 20
        let mutable wrapperIerr = 0L
        let mutable wrapperHerr = String(' ', 255)
        let mutable wrapperLen = 255L
        RefProp.SATPdll(&wrapperP, wrapperX, &wrapperKph, &wrapperT, &wrapperDl, &wrapperDv, wrapperXliq, wrapperXvap, &wrapperIerr, &wrapperHerr, &wrapperLen)
        Compare.equal wrapperT nativeT
        Compare.equal wrapperDl nativeDl
        Compare.equal wrapperDv nativeDv
        Compare.equal wrapperXliq nativeXliq
        Compare.equal wrapperXvap nativeXvap
        Compare.equal wrapperIerr nativeIerr
        Compare.equal wrapperHerr nativeHerr

    [<TestMethod>]
    member _.WMOLdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let nativeX = LibrarySetup.composition ()
        let mutable nativeWm = 0.0
        NativeDirect.WMOLdll(nativeX, &nativeWm)

        LibrarySetup.requireNativeComparison ()
        let wrapperX = LibrarySetup.composition ()
        let mutable wrapperWm = 0.0
        RefProp.WMOLdll(wrapperX, &wrapperWm)
        Compare.equal wrapperWm nativeWm

    [<TestMethod>]
    member _.INFOdll_matches_native () =
        LibrarySetup.requireNativeComparison ()
        let mutable nativeIcomp = 1L
        let mutable nativeWmm = 0.0
        let mutable nativeTtrp = 0.0
        let mutable nativeTnbpt = 0.0
        let mutable nativeTc = 0.0
        let mutable nativePc = 0.0
        let mutable nativeDc = 0.0
        let mutable nativeZc = 0.0
        let mutable nativeAcf = 0.0
        let mutable nativeDip = 0.0
        let mutable nativeRgas = 0.0
        NativeDirect.INFOdll(&nativeIcomp, &nativeWmm, &nativeTtrp, &nativeTnbpt, &nativeTc, &nativePc, &nativeDc, &nativeZc, &nativeAcf, &nativeDip, &nativeRgas)

        LibrarySetup.requireNativeComparison ()
        let mutable wrapperIcomp = 1L
        let mutable wrapperWmm = 0.0
        let mutable wrapperTtrp = 0.0
        let mutable wrapperTnbpt = 0.0
        let mutable wrapperTc = 0.0
        let mutable wrapperPc = 0.0
        let mutable wrapperDc = 0.0
        let mutable wrapperZc = 0.0
        let mutable wrapperAcf = 0.0
        let mutable wrapperDip = 0.0
        let mutable wrapperRgas = 0.0
        RefProp.INFOdll(&wrapperIcomp, &wrapperWmm, &wrapperTtrp, &wrapperTnbpt, &wrapperTc, &wrapperPc, &wrapperDc, &wrapperZc, &wrapperAcf, &wrapperDip, &wrapperRgas)
        Compare.equal wrapperWmm nativeWmm
        Compare.equal wrapperTtrp nativeTtrp
        Compare.equal wrapperTnbpt nativeTnbpt
        Compare.equal wrapperTc nativeTc
        Compare.equal wrapperPc nativePc
        Compare.equal wrapperDc nativeDc
        Compare.equal wrapperZc nativeZc
        Compare.equal wrapperAcf nativeAcf
        Compare.equal wrapperDip nativeDip
        Compare.equal wrapperRgas nativeRgas
