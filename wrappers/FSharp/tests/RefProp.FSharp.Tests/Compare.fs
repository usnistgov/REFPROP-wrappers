namespace RefProp.FSharp.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting

/// Compares a wrapper result with the matching native-DLL result.
/// Floating-point fields use the tolerances documented in wrappers/FSharp/README.md.
module Compare =
    /// Absolute tolerance used when either value is close to zero.
    let absoluteTolerance = 1e-10
    /// Relative tolerance used for larger magnitudes.
    let relativeTolerance = 1e-10

    let private floatsClose (left: float) (right: float) =
        if Double.IsNaN left && Double.IsNaN right then true
        elif Double.IsInfinity left || Double.IsInfinity right then left = right
        else
            let diff = abs (left - right)
            let scale = max (abs left) (abs right)
            diff <= absoluteTolerance || diff <= relativeTolerance * scale

    let rec private valuesEqual (left: obj) (right: obj) (path: string) =
        match left, right with
        | null, null -> ()
        | null, _ | _, null ->
            Assert.Fail($"{path}: one result is null and the other is not.")
        | :? float as l, (:? float as r) ->
            if not (floatsClose l r) then
                Assert.Fail($"{path}: native {r} and wrapper {l} differ beyond the documented tolerance.")
        | :? float32 as l, (:? float32 as r) ->
            valuesEqual (float l) (float r) path
        | :? (float[]) as l, (:? (float[]) as r) ->
            if l.Length <> r.Length then
                Assert.Fail($"{path}: array lengths {l.Length} and {r.Length} differ.")
            for i = 0 to l.Length - 1 do
                valuesEqual l[i] r[i] $"{path}[{i}]"
        | :? (int[]) as l, (:? (int[]) as r) ->
            CollectionAssert.AreEqual(r, l, $"{path}: integer arrays differ.")
        | :? string as l, (:? string as r) ->
            if r <> l then Assert.Fail($"{path}: strings differ. native '{r}' wrapper '{l}'")
        | _ ->
            let lt = left.GetType()
            let rt = right.GetType()
            if lt <> rt then
                Assert.Fail($"{path}: types {lt.FullName} and {rt.FullName} differ.")
            elif lt.IsPrimitive || lt.IsEnum || left :? decimal then
                Assert.AreEqual<obj>(right, left, $"{path}: values differ.")
            else
                let properties = lt.GetProperties()
                if properties.Length = 0 then
                    Assert.AreEqual<obj>(right, left, $"{path}: values differ.")
                else
                    for prop in properties do
                        if prop.GetIndexParameters().Length = 0 then
                            valuesEqual (prop.GetValue left) (prop.GetValue right) $"{path}.{prop.Name}"

    let equal (nativeResult: 'T) (wrapperResult: 'T) =
        valuesEqual wrapperResult nativeResult "result"
