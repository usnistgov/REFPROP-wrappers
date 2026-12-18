# Mathcad REFPROP Wrapper

The initial Mathcad wrapper was created by Jeff Henning of the Naval Nuclear Laboratory (NNL) and provided to the REFPROP community here with agreement from NNL.  Patrick Fourspring (NNL) facilitated the agreement, which also included release of a Mathematica (Wolfram Language) wrapper package, also located in this repository.

## Overview

The Mathcad wrapper provides a diverse range of add-in functions (all beginning with *rp_*) that make subsequent calls to the NIST REFPROP DLL.  These wrapper functions will retrieve the requested fluid properties for a specific fluid material and state point (based on the input parameters).  Utility functions are also provided for retrieving and setting specific NIST REFPROP parameters and version information.

This repository contains the source for building the Mathcad Prime and/or Legacy Mathcad wrappers for the NIST REFPROP materials library using a community or professional version of Microsoft Visual Studio with Visual C++.   This wrapper code, starting with version 2.0, uses [REFPROP-headers](https://github.com/CoolProp/REFPROP-headers) to make calls directly to the Legacy API functions in REFPROP.dll (or REFPRP64.dll) when NIST REFPROP 9.1.1 or later is installed.  Version 2.1 contains significant enhancements to implement the High-Level API when NIST REFPROP 10.0 or later is installed.  PTC Mathcad only runs on the MS Windows platform.  Version 2.1.1 provides a CMake script to facilitate local compiling of the wrapper as well as some minor, edge case, startup bug fixes.

> **NOTE:** _The precompiled Custom Function DLL is now available [below](#installing-the-pre-compiled-dll-for-mathcad-prime)_!
  

------
## Prerequisites

The prerequisites for building and running the REFPROP add-in for Mathcad are:  
  
1. Mathcad Prime (tested up to version 12) (_see NOTE_)  

2. NIST REFPROP 9.1.1 or later ( _available from [NIST](https://www.nist.gov/srd/refprop)_ ), but REFPROP 10 is preferred  

3. MS Visual Studio 2022 or later (_Professional or Community editions_), or the free-standing [Build Tools for Visual Studio](https://visualstudio.microsoft.com/downloads/)  
    **_<u>Only needed if Compiling (Building) the Add-In DLL</u>_**

4. [CMake](https://cmake.org/download/) 3.21 or later (4.2 or later for Visual Studio 2026), [Git](https://git-scm.com/downloads), and an internet connection  
    **_<u>Only needed if Compiling (Building) the Mathcad Prime Add-In DLL</u>_**

If downloading the pre-compiled windows DLL, the third and fourth requirements above are not needed.

> NOTE: While Legacy Mathcad 15 is no longer supported or distributed by PTC, 32-bit versions of this library can still be built for those who still have perpetual licenses of Legacy Mathcad (15 or earlier). However, compilation for Mathcad 15 is no longer being tested, supported, or developed.  
  
 
------
# Installing the Pre-compiled DLL for Mathcad Prime

To download and run the latest wrapper version in Mathcad Prime:

1. Download the latest DLL file by clicking on the file name here [PrimeREFPROPWrapper.dll](https://nist-srd.s3.amazonaws.com/SRD23/MathCAD/PrimeREFPROPWrapper.dll).
2. Once [PrimeREFPROPWrapper.DLL](https://nist-srd.s3.amazonaws.com/SRD23/MathCAD/PrimeREFPROPWrapper.dll) is on the computer, copy it to the Mathcad Prime Custom Functions folder, usually located at: `C:\Program Files\PTC\Mathcad Prime X.0.0.0\Custom Functions`  
    - Modify `X.0.0.0` above for the version, say `10.0.0.0`.  
    - This may require admin access to your C:\ drive on hardened Windows systems.
3. Download the Mathcad Prime **_include_** file [Refprop_Units.mcdx](https://github.com/usnistgov/REFPROP-wrappers/raw/master/wrappers/Mathcad/Units/RefProp_units.mcdx), which will provide unit handling functions and simplifications for easier access to the REFPROP High-Level API and Legacy API functions.
4. Download the add-in documentation ([Mathcad Prime PDF User's Guide](https://github.com/usnistgov/REFPROP-wrappers/raw/master/wrappers/Mathcad/PrimeDocs/PrimeManual.pdf)) for reference.  
5. Refer to the on-line [NIST REFPROP DLL documentation](https://refprop-docs.readthedocs.io/en/latest/DLL/index.html) or the local PDF version installed with **NIST REFPROP** for more detailed guidance on input/output parameters of the REFPROP API functions.
6. (Optional) Mathcad Prime does not natively include Custom Functions in its Functions look-up menu.  However, this legacy feature can be implemented by installing the [CustFunc](https://github.com/henningjp/CustFunc) add-in and companion Refprop interface file.  This makes inserting raw and unit-wrapped functions infinitely easier through an `<F3>` pop-up dialog box that lists all of the functions, their syntax, and a description of each function as well as an insert button to drop the desired function right on the open Mathcad Prime worksheet.  

   Go to the [CustFunc](https://github.com/henningjp/CustFunc) Github repository for complete instructions on obtaining and installing the latest release of this add-in.

------

# Building the Mathcad Custom Function DLL

## Building the **Mathcad Prime** DLL

The Mathcad Prime DLL is built with CMake, which finds the newest version of Mathcad Prime on the machine that has the files for building custom functions (`mcaduser.lib` and `MCADINCL.H`), and always makes a 64-bit Release build.

1. Make sure that Visual Studio 2022 or later, or Build Tools for Visual Studio 2022 or later, is installed with the **Desktop development with C++** workload.  The build needs only the Microsoft C++ compiler, not the Visual Studio editor.
    > NOTE: You can get the latest Community Edition of Visual Studio at: https://visualstudio.microsoft.com/vs/community/ and signing up for free in the Dev Essentials community.  This community version is for students and open-source developers.  Commercial users should use Visual Studio Professional.
2. Open a terminal in the directory where you want to keep the source code, and clone this repository.  The submodules are not needed.

        git clone https://github.com/usnistgov/REFPROP-wrappers.git

3. In the same terminal, go to the `wrappers/Mathcad` directory of the repository and create the build directory.  If it already exists from an earlier build, delete it first.

        cd REFPROP-wrappers/wrappers/Mathcad
        mkdir buildPrime
        cd buildPrime

    > NOTE: The build directory can have any name, but Git ignores it only if the name starts with `build`, for example `buildPrime` or `build-Mathcad`.  Do not use `build15`, which holds the Legacy Mathcad 15 project files.  These instructions use `buildPrime`.

4. Configure the build.  Note that the `Using Mathcad Prime at` line in the output shows which version of Mathcad Prime was found.

        cmake ..

5. Build the DLL.  This creates `buildPrime\Release\PrimeREFPROPWrapper.dll` and does not change your Mathcad Prime installation.

        cmake --build . --config Release

6. Close Mathcad Prime, then copy the DLL to the Mathcad Prime `Custom Functions` folder.  This replaces any `PrimeREFPROPWrapper.dll` already there, and may need a terminal that was opened with **Run as administrator**.

        cmake --install . --config Release

7. Restart Mathcad Prime to load the new DLL.

Configuring also creates a Visual Studio solution file in the `buildPrime` directory, which can be opened to browse or build the project.  Everything in `buildPrime` is generated, so make any build changes in `CMakeLists.txt`.

The version shown on the **Details** tab of the DLL's Properties dialog comes from `rpVersion` in `src/Refprop.cpp`, which is also the version that `rp_getvers` returns.

### Using a Different Version of Visual Studio

CMake uses the newest version of Visual Studio on your computer.  To use another one, name it in step 4:

    cmake .. -G "Visual Studio 17 2022"

Run `cmake --help` to list the names that your version of CMake supports.  The Ninja and NMake generators also work from an **x64 Native Tools Command Prompt**; they create the DLL in `buildPrime` instead of `buildPrime\Release`.

### Using a Different Compiler

`CMakeLists.txt` is set up for the Microsoft C++ compiler only, and configuring stops with an error if CMake selects another one.  This can happen when, for example, MSYS2 is first on the PATH.  Use the `-G` option above to select Visual Studio instead.

Other 64-bit Windows compilers, such as GCC, Clang, and Intel C++, should also be usable, because the Mathcad Prime library has a plain C interface.  They are not supported here and need some work to configure.

<details>
<summary>Changes needed for other compilers</summary>

With the changes below, MSYS2 GCC 16.2 builds a DLL that registers all of the functions, but that DLL has not been tested in Mathcad Prime.  Clang and Intel C++ have not been tried.

- Remove the compiler check from `CMakeLists.txt`.
- Replace the `/ENTRY:DllEntryPoint` linker option with the one for your compiler (`-Wl,-e,DllEntryPoint` for GCC).  Without it, the DLL loads but Mathcad Prime finds no functions.
- Add any standard headers that your compiler reports as missing (`<cfloat>`, `<cmath>`, and `<cstring>` for GCC).
- Link the compiler's own runtime libraries into the DLL (`-static` for GCC), so that Mathcad Prime does not have to find them.
- For GCC, add `set_target_properties(PrimeREFPROPWrapper PROPERTIES PREFIX "")`.  Otherwise the DLL is named `libPrimeREFPROPWrapper.dll` and does not replace an existing `PrimeREFPROPWrapper.dll`.

</details>

### Using a Different Version of Mathcad Prime

To use a version of Mathcad Prime other than the newest one, or one that is not under `C:\Program Files\PTC`, give its directory in step 4:

    cmake .. -DREFPROP_PRIME_ROOT="C:\Program Files\PTC\Mathcad Prime 10.0.0.0"

That directory must have `mcaduser.lib` and `MCADINCL.H` in its `Custom Functions` folder.

### REFPROP-headers

Step 4 downloads the [REFPROP-headers](https://github.com/CoolProp/REFPROP-headers) files into the build directory, so the Mathcad Prime build does not need the `externals/REFPROP-headers` submodule.

> NOTE: `CMakeLists.txt` is pinned to a newer version of REFPROP-headers than the one this repository's `externals/REFPROP-headers` submodule currently uses.

### Function Look-up in Mathcad Prime

There is no built-in interface file facility for Custom Functions in Prime at this time.  However, this legacy feature can be implemented by installing the [CustFunc](https://github.com/henningjp/CustFunc) DLL add-in and companion `Refprop_EN.xml` interface file.  This makes inserting raw and unit-wrapped functions infinitely easier through an `<F3>` pop-up dialog box that lists all of the functions, their syntax, and a description of each function as well as an insert button to drop the desired function right on the open Mathcad Prime worksheet.  This additional add-in provides an interface file for the **Refprop** add-in.  

Go to the [CustFunc](https://github.com/henningjp/CustFunc) Github repository for complete instructions on obtaining and installing the latest release of this add-in and companion interface files.  This DLL loads cleanly along with the REFPROP DLL in Mathcad Prime.

## Building the **Legacy Mathcad 15** (unsupported) add-in DLL

One can also use the same code to [build a 32-bit add-in for Legacy Mathcad](BuildLegacyMathcadDLL.md), however, that functionality is no longer tested or supported.  Use at your own risk.

------

# Using the RefProp Add-in in Mathcad Prime

With the Mathcad wrapper DLL compiled and copied to the appropriate Mathcad directories, the RefProp functions, which all begin with the prefix "rp_", will be directly available for use in Mathcad.  Unfortunately, Mathcad Prime does not yet have the facility to list custom functions as of Mathcad Prime 12.0.  A User's Guide for Mathcad Prime can be found in PDF format in the PrimeDocs folder of this repository.
  
In addition, the file `Units\RefProp_Units.mcdx` is available in Mathcad Prime format.  By including this reference worksheet in your own worksheets, all of the RefProp functions will be available through pre-defined user functions that provide:
- Function names in standard mathematical, thermodynamic notation, including Greek symbols,
- Unit handling to convert any parameters to the correct units and return values with units already applied, and
- Automatic handling of the Output array, single value returns, and string results from the High-Level API functions available with REFPROP 10.

See the add-in documentation ([Mathcad Prime PDF User's Guide](https://github.com/usnistgov/REFPROP-wrappers/raw/master/wrappers/Mathcad/PrimeDocs/PrimeManual.pdf)) as well as the [NIST REFPROP DLL documentation](https://refprop-docs.readthedocs.io/en/latest/DLL/index.html) for instructions on using these functions.  As of version 2.1 of this add-in, functions are provided for both the

* [High-Level API](High-LevelAPI.md) function calls from REFPROP 10 or later, and  

* [Legacy API](LegacyAPI.md) function calls available with REFPROP 9.1.1 and later.

> **RECOMMENDED:** All API functions can be easily looked up and inserted into the worksheet using 
> the [CustFunc](https://github.com/henningjp/CustFunc) add-in, making the RefProp Add-in infinitely more 
> usable in Mathcad Prime. This add-in provides a convenient Mathcad Prime pop-up window with all 
> of the REFPROP API functions listed by category, syntax and usage notes for each function, 
> and an Insert button to place the API function at the current cursor location. Raw API 
> functions can be looked up and inserted as well as the unit-wrapped functions. 
>  
> Go to the [CustFunc](https://github.com/henningjp/CustFunc) Github repository for complete instructions on 
> obtaining and installing the latest release of this add-in and companion REFPROP interface files. 

------
## A Note on Cloning and Transferring this Git Repository

In order to properly transfer the Mathcad Handbook and Units directories, which consists of several Mathcad worksheets with the `.xmcd` and `.mcdx` file extensions, a `.gitattributes` file is needed (downloaded in the clone) with the following lines in it:  

    *.xmcd binary
    *.xmcdz binary
    *.mcdx binary

While the Mathcad 15 Handbook worksheets are XML and not binary, this attribute will keep git from messing with the CRLF on the line endings in the XML worksheets, corrupting them and making them unusable when committed or transferred to and from a Git remote repository.	

