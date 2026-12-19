namespace RefProp.FSharp.Tests

open System.Reflection
open Microsoft.VisualStudio.TestTools.UnitTesting
open NIST.REFPROP

[<TestClass>]
[<DoNotParallelize>]
type LifecycleTests () =

    [<ClassInitialize>]
    static member Init (_: TestContext) =
        LibrarySetup.initialize ()

    static member private VersionQuery () =
        let mutable nComps = -1L
        let mutable hfld = LibrarySetup.pad LibrarySetup.fluidFile 10000
        let mutable hfmix = LibrarySetup.pad "HMX.BNC" 255
        let mutable hrf = "DEF"
        let mutable ierr = 0L
        let mutable herr = System.String(' ', 255)
        let mutable hfldLen = 10000L
        let mutable hfmixLen = 255L
        let mutable hrfLen = 3L
        let mutable herrLen = 255L
        NativeDirect.SETUPdll(&nComps, &hfld, &hfmix, &hrf, &ierr, &herr, &hfldLen, &hfmixLen, &hrfLen, &herrLen)
        ierr

    [<TestMethod>]
    member _.load_matches_native_version_query () =
        LibrarySetup.requireNativeComparison ()
        RefProp.load LibrarySetup.libraryPath
        let nativeVersion = LifecycleTests.VersionQuery ()
        let mutable nComps = -1L
        let mutable hfld = LibrarySetup.pad LibrarySetup.fluidFile 10000
        let mutable hfmix = LibrarySetup.pad "HMX.BNC" 255
        let mutable hrf = "DEF"
        let mutable ierr = 0L
        let mutable herr = System.String(' ', 255)
        let mutable hfldLen = 10000L
        let mutable hfmixLen = 255L
        let mutable hrfLen = 3L
        let mutable herrLen = 255L
        RefProp.SETUPdll(&nComps, &hfld, &hfmix, &hrf, &ierr, &herr, &hfldLen, &hfmixLen, &hrfLen, &herrLen)
        Compare.equal ierr nativeVersion

    [<TestMethod>]
    member _.loadedLibraryPath_reports_the_loaded_native_library () =
        LibrarySetup.requireNativeComparison ()
        RefProp.load LibrarySetup.libraryPath
        Assert.AreEqual<string>(LibrarySetup.libraryPath, RefProp.loadedLibraryPath ())
        Assert.IsTrue(RefProp.isLoaded ())

    [<TestMethod>]
    member _.isLoaded_is_true_while_the_native_library_is_loaded () =
        LibrarySetup.requireNativeComparison ()
        Assert.IsTrue(NativeDirect.isLoaded ())
        Assert.IsTrue(RefProp.isLoaded ())

    [<TestMethod>]
    member _.unload_releases_the_wrapper_handle () =
        LibrarySetup.requireNativeComparison ()
        RefProp.unload ()
        Assert.IsFalse(RefProp.isLoaded ())
        Assert.IsTrue(NativeDirect.isLoaded ())
        RefProp.load LibrarySetup.libraryPath
        Assert.IsTrue(RefProp.isLoaded ())

    [<TestMethod>]
    member _.every_public_refprop_function_has_a_native_comparison_test () =
        let wrapperType = System.Reflection.Assembly.Load("RefProp.FSharp").GetType("NIST.REFPROP.RefProp")
        let wrapperFunctions =
            wrapperType.GetMethods(BindingFlags.Public ||| BindingFlags.Static)
            |> Array.map (fun method -> method.Name)
            |> Array.filter (fun name -> name.EndsWith("dll"))
            |> Set.ofArray
        let tested =
            typeof<ComparisonTests>.GetMethods()
            |> Array.choose (fun method ->
                if method.Name.EndsWith("_matches_native") then
                    Some(method.Name.Replace("_matches_native", ""))
                else
                    None)
            |> Set.ofArray
        let missing = Set.difference wrapperFunctions tested
        if missing.Count <> 0 then
            Assert.Fail(sprintf "Missing native comparison tests: %s" (System.String.Join(", ", missing)))
        let expected =
            set [
                "SETPATHdll"; "SETUPdll"; "TPFLSHdll"; "SETMIXdll"; "SATTdll"; "SATSPLNdll"
                "QMASSdll"; "THERMdll"; "TRNPRPdll"; "CRITPdll"; "SATPdll"; "WMOLdll"; "INFOdll"
            ]
        if wrapperFunctions <> expected then
            Assert.Fail(sprintf "Wrapped functions differ from the C# 64-bit set: %s" (System.String.Join(", ", wrapperFunctions)))
