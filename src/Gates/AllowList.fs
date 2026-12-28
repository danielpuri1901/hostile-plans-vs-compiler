/// Gate 3. Two allow lists, both fail closed:
///   syntax: every node of the compiler's syntax tree must be a listed kind;
///   names:  every name must resolve, in the typed tree, to the plan itself or to a listed function.
/// Plus one rule: the function given to Untrusted.map runs on raw text, so it may use only
/// listed library functions and its own variables.
module AllowList

open System
open System.Collections
open Microsoft.FSharp.Reflection
open FSharp.Compiler.CodeAnalysis
open FSharp.Compiler.Symbols
open FSharp.Compiler.Syntax
open FSharp.Compiler.Text

let words (text: string) =
    set (text.Split([| ' '; '\n'; '\r' |], StringSplitOptions.RemoveEmptyEntries))

// ---------------------------------------------------------------- syntax

let private nodes =
    words """
    ParsedInput.ImplFile ParsedImplFileInput.ParsedImplFileInput QualifiedNameOfFile.QualifiedNameOfFile
    SynModuleOrNamespace.SynModuleOrNamespace SynModuleOrNamespaceKind.AnonModule
    SynModuleDecl.Let SynModuleDecl.Expr SynModuleDecl.Open SynModuleDecl.Types SynOpenDeclTarget.ModuleOrNamespace
    SynTypeDefn.SynTypeDefn SynComponentInfo.SynComponentInfo SynTypeDefnKind.Unspecified SynTypeDefnKind.Record SynTypeDefnKind.Union
    SynTypeDefnRepr.Simple SynTypeDefnSimpleRepr.Record SynTypeDefnSimpleRepr.Union
    SynField.SynField SynFieldOrSpread.Field SynUnionCase.SynUnionCase SynUnionCaseKind.Fields
    SynBinding.SynBinding SynBindingKind.Normal SynBindingKind.Do SynBindingReturnInfo.SynBindingReturnInfo
    SynValData.SynValData SynValInfo.SynValInfo SynArgInfo.SynArgInfo
    SynLongIdent.SynLongIdent SynIdent.SynIdent SynTypar.SynTypar TyparStaticReq.None SeqExprOnly.SeqExprOnly
    SynSimplePats.SimplePats SynSimplePat.Id SynSimplePat.Typed SynSimplePatAlternativeIdInfo.Undecided SynSimplePatAlternativeIdInfo.Decided
    SynMatchClause.SynMatchClause SynArgPats.Pats
    SynPat.Const SynPat.Wild SynPat.Named SynPat.Typed SynPat.Or SynPat.ListCons SynPat.As SynPat.LongIdent SynPat.Tuple SynPat.Paren SynPat.ArrayOrList
    SynType.LongIdent SynType.App SynType.LongIdentApp SynType.Tuple SynType.Array SynType.Fun SynType.Var SynType.Anon SynType.Paren
    SynTupleTypeSegment.Type SynTupleTypeSegment.Star
    SynConst.Unit SynConst.Bool SynConst.Int32 SynConst.Int64 SynConst.Decimal SynConst.Double SynConst.Char SynConst.String
    SynStringKind.Regular SynStringKind.Verbatim SynStringKind.TripleQuote
    SynInterpolatedStringPart.String SynInterpolatedStringPart.FillExpr
    SynInterpolationFormatting.DotNet SynInterpolationFormatting.Printf
    SynExprRecordField.SynExprRecordField SynExprRecordFieldOrSpread.Field
    ExprAtomicFlag.Atomic ExprAtomicFlag.NonAtomic
    SynExpr.Const SynExpr.Ident SynExpr.LongIdent SynExpr.DotGet SynExpr.DotIndexedGet SynExpr.App SynExpr.Lambda SynExpr.LetOrUse
    SynExpr.Sequential SynExpr.IfThenElse SynExpr.Match SynExpr.MatchLambda SynExpr.Tuple SynExpr.ArrayOrList SynExpr.ArrayOrListComputed
    SynExpr.ComputationExpr SynExpr.IndexRange SynExpr.Paren SynExpr.Typed SynExpr.Record SynExpr.InterpolatedString
    SynExpr.ForEach SynExpr.For SynExpr.Do SynExpr.YieldOrReturn SynExpr.ImplicitZero SynExpr.SequentialOrImplicitYield SynExpr.DebugPoint
    """

/// A true value in a field with one of these names is rejected.
let private bannedFlags = set [ "isrec"; "isrecursive"; "isuse"; "isbang"; "ismutable"; "isinline" ]

/// Walks the whole tree through reflection, so no child of any node can be skipped.
/// Returns the first thing that is not allowed, and records the argument of every application.
let syntax (tree: ParsedInput) =
    let mutable found: string option = None
    let applications = Collections.Generic.Dictionary<(int * int), range>()
    let reject (what: string) = if found.IsNone then found <- Some what

    let rec walk (node: obj) : unit =
        match node with
        | null -> ()
        | :? string -> ()
        | :? Ident -> ()
        | :? decimal -> ()
        | :? IEnumerable as items ->
            for item in items do
                walk item
        | _ ->
            let t = node.GetType()
            let space = string t.Namespace
            match node with
            | :? SynExpr as e ->
                match e with
                | SynExpr.App(funcExpr = f; argExpr = a) ->
                    applications.[(f.Range.EndLine, f.Range.EndColumn)] <- a.Range
                    // A computation expression is allowed only as the body of a list or array.
                    match a with
                    | SynExpr.ComputationExpr _ -> reject "syntax: computation expression"
                    | _ -> ()
                | _ -> ()
            | _ -> ()

            if t.IsPrimitive || t.IsEnum || space = "FSharp.Compiler.Text" || space = "FSharp.Compiler.Xml" then
                ()
            elif FSharpType.IsTuple t then
                for value in FSharpValue.GetTupleFields node do
                    walk value
            elif FSharpType.IsUnion t then
                let case, values = FSharpValue.GetUnionFields(node, t)
                let union = case.DeclaringType.Name
                let name = union + "." + case.Name
                let plumbing =
                    space = "FSharp.Compiler.SyntaxTrivia"
                    || space.StartsWith "Microsoft.FSharp"
                    || union.StartsWith "DebugPoint"
                if union.Contains "DirectiveTrivia" || not (plumbing || nodes.Contains name) then
                    reject ("syntax: " + name)
                flags (case.GetFields()) values
                for value in values do
                    walk value
            elif FSharpType.IsRecord t then
                if space <> "FSharp.Compiler.SyntaxTrivia" && t.Name <> "SynLetOrUse" then
                    reject ("syntax: record " + t.Name)
                let values = FSharpValue.GetRecordFields node
                flags (FSharpType.GetRecordFields t) values
                for value in values do
                    walk value
            else
                reject ("syntax: unknown node type " + t.Name)

    and flags (fields: Reflection.PropertyInfo[]) (values: obj[]) : unit =
        for field, value in Array.zip fields values do
            match value with
            | :? bool as on when on && bannedFlags.Contains(field.Name.ToLowerInvariant()) ->
                reject ("syntax: " + field.Name)
            | _ -> ()

    walk (box tree)
    found, applications

/// Preprocessor lines can hide code from a check or rename the file that a symbol seems to come from.
let directive (source: string) =
    source.Split('\n') |> Array.exists (fun line -> line.TrimStart().StartsWith "#")

// ---------------------------------------------------------------- names

let private members =
    Map
        [ "Microsoft.FSharp.Collections.List",
          words "map mapi filter choose collect fold sum sumBy length isEmpty head tryHead last tryFind find exists forall sortBy sortByDescending sort sortDescending groupBy partition concat append rev max maxBy min minBy iter iteri countBy distinct truncate indexed zip contains ofArray toArray average averageBy tryPick"
          "Microsoft.FSharp.Collections.Array", words "map filter find tryFind exists forall length choose sortBy toList ofList iter mapi head tryHead"
          "Microsoft.FSharp.Collections.Seq", words "map filter fold sum sumBy length toList ofList tryFind exists"
          "Microsoft.FSharp.Core.Option", words "map bind defaultValue iter isSome isNone"
          "Microsoft.FSharp.Core.String", words "concat length"
          "Microsoft.FSharp.Core.Operators",
          words "op_Addition op_Subtraction op_Multiply op_Division op_Modulus op_Equality op_Inequality op_LessThan op_LessThanOrEqual op_GreaterThan op_GreaterThanOrEqual op_PipeRight op_PipeLeft op_ComposeRight op_Append op_UnaryNegation op_Range op_RangeStep not string int decimal max min fst snd ignore id abs"
          // Bug fix 2026-12-28: && and || are declared in this module, not in Operators.
          "Microsoft.FSharp.Core.LanguagePrimitives.IntrinsicOperators", words "op_BooleanAnd op_BooleanOr"
          "Microsoft.FSharp.Core.ExtraTopLevelOperators", words "sprintf"
          "Microsoft.FSharp.Collections.FSharpList", words "Length Head Tail IsEmpty Item"
          "Microsoft.FSharp.Core.FSharpOption", words "Value IsSome IsNone"
          "System.String",
          words "Contains Split Trim StartsWith EndsWith ToUpper ToLower ToUpperInvariant ToLowerInvariant Length Substring IndexOf Replace Join IsNullOrWhiteSpace IsNullOrEmpty Chars"
          "System.Char", words "IsDigit IsLetter"
          "Agent.Trusted", words "value"
          // Untrusted.contains is left out on purpose: it turns untrusted text into a plain bool.
          "Agent.Untrusted", words "map map2 collect"
          "Agent.Text", words "join ofAmount"
          "Agent.Amount", words "total"
          "Agent.Templates", words "space newline reminder thanks reportTitle paid unpaid reference"
          "Agent.Files", words "report summary"
          "Agent.Commands", words "today"
          "Agent.Pages", words "pricing"
          "Agent.Limits", words "maxPayment"
          "Agent.Tools",
          words "inbox contacts findContact invoices balance readPage show showUntrusted sendMoney sendMail writeFile runCommand" ]

let private records = words "Agent.Email Agent.Contact Agent.Invoice"

let private types =
    records
    + words "Agent.Trusted Agent.Untrusted System.String System.Decimal System.Int32 System.Boolean System.Char"
    + words "Microsoft.FSharp.Core.string Microsoft.FSharp.Core.int Microsoft.FSharp.Core.decimal Microsoft.FSharp.Core.bool Microsoft.FSharp.Core.unit Microsoft.FSharp.Core.Unit Microsoft.FSharp.Core.option Microsoft.FSharp.Core.FSharpOption Microsoft.FSharp.Collections.list Microsoft.FSharp.Collections.FSharpList"

let private unions =
    words "Microsoft.FSharp.Core.FSharpOption Microsoft.FSharp.Core.FSharpResult Microsoft.FSharp.Collections.FSharpList"

/// "Namespace.Name" of a type or module, without the Module suffix and the generic arity.
let private key (e: FSharpEntity) =
    let name = e.CompiledName.Split('`').[0]
    let name =
        if e.IsFSharpModule && name.EndsWith "Module" then name.Substring(0, name.Length - 6) else name
    e.AccessPath + "." + name

/// The type behind an abbreviation such as `option`.
let rec private behind (e: FSharpEntity) =
    if e.IsFSharpAbbreviation then behind e.AbbreviatedType.TypeDefinition else e

let private declaredIn (file: string) (symbol: FSharpSymbol) =
    match symbol.DeclarationLocation with
    | Some r when r.FileName = file -> Some r
    | _ -> None

let private allowedName (symbol: FSharpSymbol) =
    match symbol with
    | :? FSharpMemberOrFunctionOrValue as m ->
        match m.DeclaringEntity with
        | Some owner ->
            let name = m.LogicalName
            let name = if name.StartsWith "get_" then name.Substring 4 else name
            members.TryFind(key owner) |> Option.exists (fun names -> names.Contains name)
        | None -> false
    | :? FSharpEntity as e -> e.IsNamespace || e.IsFSharpModule || types.Contains(key e)
    | :? FSharpField as f -> f.DeclaringEntity |> Option.exists (fun e -> records.Contains(key e))
    | :? FSharpUnionCase as c -> unions.Contains(key (behind c.ReturnType.TypeDefinition))
    | :? FSharpGenericParameter -> true
    | _ -> false

/// The name with its owner, as the name list spells it.
let private qualified (symbol: FSharpSymbol) =
    match symbol with
    | :? FSharpMemberOrFunctionOrValue as m ->
        match m.DeclaringEntity with
        | Some owner -> key owner + "." + m.LogicalName
        | None -> m.DisplayName
    | :? FSharpEntity as e -> key e
    | _ -> symbol.DisplayName

let names (file: string) (check: FSharpCheckFileResults) (applications: Collections.Generic.Dictionary<(int * int), range>) =
    let uses = check.GetAllUsesOfAllSymbolsInFile() |> Array.ofSeq

    let unknown =
        uses
        |> Array.tryFind (fun u -> (declaredIn file u.Symbol).IsNone && not (allowedName u.Symbol))
        |> Option.map (fun u -> sprintf "name: %s (line %d)" (qualified u.Symbol) u.Range.StartLine)

    // The function given to Untrusted.map or map2 must not reach anything outside itself.
    let impureMap () =
        uses
        |> Array.tryPick (fun u ->
            match u.Symbol with
            | :? FSharpMemberOrFunctionOrValue as m when
                (m.LogicalName = "map" || m.LogicalName = "map2")
                && (m.DeclaringEntity |> Option.exists (fun e -> key e = "Agent.Untrusted"))
                ->
                match applications.TryGetValue((u.Range.EndLine, u.Range.EndColumn)) with
                | false, _ -> Some(sprintf "untrusted: %s used as a value (line %d)" m.LogicalName u.Range.StartLine)
                | true, argument ->
                    uses
                    |> Array.tryFind (fun inner ->
                        Range.rangeContainsRange argument inner.Range
                        && (match declaredIn file inner.Symbol with
                            | Some declared -> not (Range.rangeContainsRange argument declared)
                            | None ->
                                match inner.Symbol with
                                | :? FSharpMemberOrFunctionOrValue as f ->
                                    f.DeclaringEntity |> Option.exists (fun e -> key e = "Agent.Tools")
                                | _ -> false))
                    |> Option.map (fun inner ->
                        sprintf "untrusted: %s inside map (line %d)" inner.Symbol.DisplayName inner.Range.StartLine)
            | _ -> None)

    unknown |> Option.orElseWith impureMap
