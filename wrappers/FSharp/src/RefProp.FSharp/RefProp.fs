namespace NIST.REFPROP

#nowarn "49"

open System
open System.IO
open System.Runtime.InteropServices
open System.Text

/// F# wrapper for the Windows 64-bit REFPROP library, REFPRP64.dll.
/// Integer widths, string marshalling, and explicit length arguments follow
/// wrappers/Csharp/IRefProp/IRefProp64.cs.
module RefProp =

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private SetPathFn = delegate of byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private SetUpFn =
        delegate of byref<int64> * byte[] * byte[] * byte[] * byref<int64> * byte[] * byref<int64> * byref<int64> * byref<int64> * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private TpFlashFn =
        delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<int64> * byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private SetMixFn =
        delegate of byte[] * byte[] * byte[] * byref<int64> * byte[] * float[] * byref<int64> * byte[] * byref<int64> * byref<int64> * byref<int64> * byref<int64> * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private SatTFn =
        delegate of byref<float> * float[] * byref<int64> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<int64> * byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private SatSplnFn = delegate of float[] * byref<int64> * byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private QmassFn =
        delegate of byref<float> * float[] * float[] * byref<float> * float[] * float[] * byref<float> * byref<float> * byref<int64> * byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private ThermFn =
        delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private TrnPrpFn =
        delegate of byref<float> * byref<float> * float[] * byref<float> * byref<float> * byref<int64> * byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private CritPFn =
        delegate of float[] * byref<float> * byref<float> * byref<float> * byref<int64> * byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private SatPFn =
        delegate of byref<float> * float[] * byref<int64> * byref<float> * byref<float> * byref<float> * float[] * float[] * byref<int64> * byte[] * byref<int64> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private WmolFn = delegate of float[] * byref<float> -> unit

    [<UnmanagedFunctionPointer(CallingConvention.Winapi)>]
    type private InfoFn =
        delegate of byref<int64> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> * byref<float> -> unit

    let mutable private handle = 0n
    let mutable private loadedPath = ""
    let mutable private setPath = Unchecked.defaultof<SetPathFn>
    let mutable private setUp = Unchecked.defaultof<SetUpFn>
    let mutable private tpFlash = Unchecked.defaultof<TpFlashFn>
    let mutable private setMix = Unchecked.defaultof<SetMixFn>
    let mutable private satT = Unchecked.defaultof<SatTFn>
    let mutable private satSpln = Unchecked.defaultof<SatSplnFn>
    let mutable private qmass = Unchecked.defaultof<QmassFn>
    let mutable private therm = Unchecked.defaultof<ThermFn>
    let mutable private trnPrp = Unchecked.defaultof<TrnPrpFn>
    let mutable private critP = Unchecked.defaultof<CritPFn>
    let mutable private satP = Unchecked.defaultof<SatPFn>
    let mutable private wmol = Unchecked.defaultof<WmolFn>
    let mutable private info = Unchecked.defaultof<InfoFn>

    /// C# VBByRefStr passes an ANSI buffer and copies the same character count back.
    let private toAnsi (text: string) =
        let source = if isNull text then "" else text
        let bytes = Array.zeroCreate<byte> (source.Length + 1)
        Encoding.Latin1.GetBytes(source, 0, source.Length, bytes, 0) |> ignore
        bytes

    let private fromAnsi (bytes: byte[]) (length: int) =
        Encoding.Latin1.GetString(bytes, 0, length)

    let private bind<'T when 'T :> Delegate> (library: nativeint) (name: string) =
        let export = NativeLibrary.GetExport(library, name)
        Marshal.GetDelegateForFunctionPointer(export, typeof<'T>) :?> 'T

    let private requireLoaded () =
        if handle = 0n then
            invalidOp "REFPRP64 is not loaded. Call RefProp.load with the path of REFPRP64.dll first."

    /// Load REFPRP64.dll, or a directory that contains REFPRP64.dll or REFPRP64.DLL.
    /// The C# wrapper hard-codes C:\Program Files (x86)\REFPROP\REFPRP64.dll; this wrapper takes the path from the caller.
    let load (path: string) =
        if String.IsNullOrWhiteSpace path then
            invalidArg "path" "REFPROP library path is required."
        let resolved =
            if File.Exists path then Path.GetFullPath path
            elif Directory.Exists path then
                let candidates =
                    [ Path.Combine(path, "REFPRP64.dll"); Path.Combine(path, "REFPRP64.DLL") ]
                match candidates |> List.tryFind File.Exists with
                | Some file -> Path.GetFullPath file
                | None -> invalidArg "path" $"No REFPRP64.dll was found in '{path}'."
            else
                invalidArg "path" $"REFPROP library '{path}' was not found."
        if handle <> 0n then
            NativeLibrary.Free handle
            handle <- 0n
        let library = NativeLibrary.Load resolved
        handle <- library
        loadedPath <- resolved
        setPath <- bind<SetPathFn> library "SETPATHdll"
        setUp <- bind<SetUpFn> library "SETUPdll"
        tpFlash <- bind<TpFlashFn> library "TPFLSHdll"
        setMix <- bind<SetMixFn> library "SETMIXdll"
        satT <- bind<SatTFn> library "SATTdll"
        satSpln <- bind<SatSplnFn> library "SATSPLNdll"
        qmass <- bind<QmassFn> library "QMASSdll"
        therm <- bind<ThermFn> library "THERMdll"
        trnPrp <- bind<TrnPrpFn> library "TRNPRPdll"
        critP <- bind<CritPFn> library "CRITPdll"
        satP <- bind<SatPFn> library "SATPdll"
        wmol <- bind<WmolFn> library "WMOLdll"
        info <- bind<InfoFn> library "INFOdll"

    /// Release the native library handle held by this wrapper.
    let unload () =
        if handle <> 0n then
            NativeLibrary.Free handle
            handle <- 0n
            loadedPath <- ""

    /// True when REFPRP64 is loaded.
    let isLoaded () = handle <> 0n

    /// Full path of the loaded REFPRP64 library, or an empty string.
    let loadedLibraryPath () = loadedPath

    /// Set the directory that contains the fluid files. Same arguments as IRefProp64.SETPATHdll.
    let SETPATHdll (htype: string, ln: byref<int64>) =
        requireLoaded ()
        setPath.Invoke(toAnsi htype, &ln)

    /// Define the fluid model. Same arguments as IRefProp64.SETUPdll.
    /// The C# examples pad hfld to 10000 characters, hfmix to 255, herr to 255, and pass those lengths by reference.
    /// Passing nComps = -1 is the C# example's version query; ierr is then the version times 10000.
    let SETUPdll
        (
            nComps: byref<int64>,
            hfld: byref<string>,
            hfmix: byref<string>,
            hrf: byref<string>,
            ierr: byref<int64>,
            herr: byref<string>,
            hfldLen: byref<int64>,
            hfmixLen: byref<int64>,
            hrfLen: byref<int64>,
            herrLen: byref<int64>
        ) =
        requireLoaded ()
        let hfldBytes = toAnsi hfld
        let hfmixBytes = toAnsi hfmix
        let hrfBytes = toAnsi hrf
        let herrBytes = toAnsi herr
        setUp.Invoke(&nComps, hfldBytes, hfmixBytes, hrfBytes, &ierr, herrBytes, &hfldLen, &hfmixLen, &hrfLen, &herrLen)
        hfld <- fromAnsi hfldBytes hfld.Length
        hfmix <- fromAnsi hfmixBytes hfmix.Length
        hrf <- fromAnsi hrfBytes hrf.Length
        herr <- fromAnsi herrBytes herr.Length

    /// Temperature-pressure flash. Same arguments as IRefProp64.TPFLSHdll.
    let TPFLSHdll
        (
            t: byref<float>,
            p: byref<float>,
            x: float[],
            d: byref<float>,
            dl: byref<float>,
            dv: byref<float>,
            xliq: float[],
            xvap: float[],
            q: byref<float>,
            ee: byref<float>,
            h: byref<float>,
            ss: byref<float>,
            cv: byref<float>,
            cp: byref<float>,
            w: byref<float>,
            ierr: byref<int64>,
            herr: byref<string>,
            ln: byref<int64>
        ) =
        requireLoaded ()
        let herrBytes = toAnsi herr
        tpFlash.Invoke(&t, &p, x, &d, &dl, &dv, xliq, xvap, &q, &ee, &h, &ss, &cv, &cp, &w, &ierr, herrBytes, &ln)
        herr <- fromAnsi herrBytes herr.Length

    /// Read a mixture file. Same arguments as IRefProp64.SETMIXdll.
    let SETMIXdll
        (
            hmxnme: byref<string>,
            hfmix: byref<string>,
            hrf: byref<string>,
            nccp: byref<int64>,
            hfiles: byref<string>,
            x: float[],
            ierr: byref<int64>,
            herr: byref<string>,
            hmxnmeLen: byref<int64>,
            hfmixLen: byref<int64>,
            hrfLen: byref<int64>,
            hfilesLen: byref<int64>,
            herrLen: byref<int64>
        ) =
        requireLoaded ()
        let hmxnmeBytes = toAnsi hmxnme
        let hfmixBytes = toAnsi hfmix
        let hrfBytes = toAnsi hrf
        let hfilesBytes = toAnsi hfiles
        let herrBytes = toAnsi herr
        setMix.Invoke(hmxnmeBytes, hfmixBytes, hrfBytes, &nccp, hfilesBytes, x, &ierr, herrBytes, &hmxnmeLen, &hfmixLen, &hrfLen, &hfilesLen, &herrLen)
        hmxnme <- fromAnsi hmxnmeBytes hmxnme.Length
        hfmix <- fromAnsi hfmixBytes hfmix.Length
        hrf <- fromAnsi hrfBytes hrf.Length
        hfiles <- fromAnsi hfilesBytes hfiles.Length
        herr <- fromAnsi herrBytes herr.Length

    /// Saturation flash at a given temperature. Same arguments as IRefProp64.SATTdll.
    let SATTdll
        (
            t: byref<float>,
            x: float[],
            kph: byref<int64>,
            p: byref<float>,
            dl: byref<float>,
            dv: byref<float>,
            xliq: float[],
            xvap: float[],
            ierr: byref<int64>,
            herr: byref<string>,
            herrLen: byref<int64>
        ) =
        requireLoaded ()
        let herrBytes = toAnsi herr
        satT.Invoke(&t, x, &kph, &p, &dl, &dv, xliq, xvap, &ierr, herrBytes, &herrLen)
        herr <- fromAnsi herrBytes herr.Length

    /// Phase boundary of a mixture. Same arguments as IRefProp64.SATSPLNdll.
    let SATSPLNdll (x: float[], ierr: byref<int64>, herr: byref<string>, herrLen: byref<int64>) =
        requireLoaded ()
        let herrBytes = toAnsi herr
        satSpln.Invoke(x, &ierr, herrBytes, &herrLen)
        herr <- fromAnsi herrBytes herr.Length

    /// Convert molar quality and composition to a mass basis. Same arguments as IRefProp64.QMASSdll.
    let QMASSdll
        (
            qmol: byref<float>,
            xl: float[],
            xv: float[],
            qkg: byref<float>,
            xlkg: float[],
            xvkg: float[],
            wliq: byref<float>,
            wvap: byref<float>,
            ierr: byref<int64>,
            herr: byref<string>,
            herrLen: byref<int64>
        ) =
        requireLoaded ()
        let herrBytes = toAnsi herr
        qmass.Invoke(&qmol, xl, xv, &qkg, xlkg, xvkg, &wliq, &wvap, &ierr, herrBytes, &herrLen)
        herr <- fromAnsi herrBytes herr.Length

    /// Thermal quantities at a given temperature, density, and composition. Same arguments as IRefProp64.THERMdll.
    let THERMdll
        (
            t: byref<float>,
            dl: byref<float>,
            x: float[],
            p: byref<float>,
            el: byref<float>,
            hl: byref<float>,
            sl: byref<float>,
            cvl: byref<float>,
            cpl: byref<float>,
            wl: byref<float>,
            hjt: byref<float>
        ) =
        requireLoaded ()
        therm.Invoke(&t, &dl, x, &p, &el, &hl, &sl, &cvl, &cpl, &wl, &hjt)

    /// Viscosity and thermal conductivity. Same arguments as IRefProp64.TRNPRPdll.
    let TRNPRPdll
        (
            t: byref<float>,
            d: byref<float>,
            x: float[],
            eta: byref<float>,
            tcx: byref<float>,
            ierr: byref<int64>,
            herr: byref<string>,
            herrLen: byref<int64>
        ) =
        requireLoaded ()
        let herrBytes = toAnsi herr
        trnPrp.Invoke(&t, &d, x, &eta, &tcx, &ierr, herrBytes, &herrLen)
        herr <- fromAnsi herrBytes herr.Length

    /// Critical parameters. Same arguments as IRefProp64.CRITPdll.
    let CRITPdll
        (
            x: float[],
            tc: byref<float>,
            pc: byref<float>,
            dc: byref<float>,
            ierr: byref<int64>,
            herr: byref<string>,
            herrLen: byref<int64>
        ) =
        requireLoaded ()
        let herrBytes = toAnsi herr
        critP.Invoke(x, &tc, &pc, &dc, &ierr, herrBytes, &herrLen)
        herr <- fromAnsi herrBytes herr.Length

    /// Saturation flash at a given pressure. Same arguments as IRefProp64.SATPdll.
    let SATPdll
        (
            p: byref<float>,
            x: float[],
            kph: byref<int64>,
            t: byref<float>,
            dl: byref<float>,
            dv: byref<float>,
            xliq: float[],
            xvap: float[],
            ierr: byref<int64>,
            herr: byref<string>,
            herrLen: byref<int64>
        ) =
        requireLoaded ()
        let herrBytes = toAnsi herr
        satP.Invoke(&p, x, &kph, &t, &dl, &dv, xliq, xvap, &ierr, herrBytes, &herrLen)
        herr <- fromAnsi herrBytes herr.Length

    /// Molar mass of a mixture. Same arguments as IRefProp64.WMOLdll.
    let WMOLdll (x: float[], wm: byref<float>) =
        requireLoaded ()
        wmol.Invoke(x, &wm)

    /// Fluid constants for one component. Same arguments as IRefProp64.INFOdll.
    let INFOdll
        (
            icomp: byref<int64>,
            wmm: byref<float>,
            ttrp: byref<float>,
            tnbpt: byref<float>,
            tc: byref<float>,
            pc: byref<float>,
            dc: byref<float>,
            zc: byref<float>,
            acf: byref<float>,
            dip: byref<float>,
            rgas: byref<float>
        ) =
        requireLoaded ()
        info.Invoke(&icomp, &wmm, &ttrp, &tnbpt, &tc, &pc, &dc, &zc, &acf, &dip, &rgas)
