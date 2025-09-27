// Copyright (c) UaiDasTpn3Ej6. All rights reserved.

using System.Diagnostics.CodeAnalysis;

// Suppress StyleCop rules that are too strict for educational projects but keep important ones
[assembly: SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1101:Prefix local calls with this", Justification = "Educational project - 'this.' prefix not required for readability")]
[assembly: SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1413:Use trailing comma in multi-line initializers", Justification = "Educational project - trailing commas not essential")]
[assembly: SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1122:Use string.Empty for empty strings", Justification = "Educational project - both string.Empty and \"\" are acceptable")]
[assembly: SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1000:The keyword 'new' should be followed by a space", Justification = "Modern C# convention uses 'new()' without space - target-typed new expressions")]

// Suppress additional layout rules that are overly strict
[assembly: SuppressMessage("StyleCop.CSharp.LayoutRules", "SA1503:Braces should not be omitted", Justification = "Educational project - single line if statements allowed for simplicity")]
[assembly: SuppressMessage("StyleCop.CSharp.LayoutRules", "SA1513:Closing brace should be followed by blank line", Justification = "Educational project - not always necessary for readability")]
[assembly: SuppressMessage("StyleCop.CSharp.LayoutRules", "SA1515:Single-line comment should be preceded by blank line", Justification = "Educational project - comments can be inline for explanations")]
[assembly: SuppressMessage("StyleCop.CSharp.LayoutRules", "SA1516:Elements should be separated by blank line", Justification = "Educational project - excessive blank lines not required")]

// Suppress parameter formatting rules that conflict with modern C# style
[assembly: SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1111:Closing parenthesis should be on line of last parameter", Justification = "Modern C# allows compact parameter formatting")]
[assembly: SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1116:The parameters should begin on the line after the declaration", Justification = "Modern C# allows flexible parameter formatting")]
[assembly: SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1117:The parameters should all be placed on the same line or each parameter should be placed on its own line", Justification = "Modern C# allows mixed parameter formatting for readability")]

// Suppress whitespace rules that are handled by EditorConfig
[assembly: SuppressMessage("StyleCop.CSharp.LayoutRules", "SA1028:Code should not contain trailing whitespace", Justification = "Trailing whitespace handled by EditorConfig and IDE")]

// Suppress documentation requirements for educational project
[assembly: SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "Educational project - extensive documentation already provided in comments")]
[assembly: SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1633:File should have header", Justification = "Educational project - no copyright header required")]
[assembly: SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA0001:XML comment analysis is disabled due to project configuration", Justification = "Educational project - XML documentation disabled by design")]
[assembly: SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1636:File header copyright text should match", Justification = "Educational project - no copyright required")]

// Suppress assembly-level attributes requirements
[assembly: SuppressMessage("Microsoft.Design", "CA1014:Mark assemblies with CLSCompliant", Justification = "Educational project - CLS compliance not required")]

// Suppress naming convention warnings for DTOs and ViewModels that use abbreviations
[assembly: SuppressMessage("StyleCop.CSharp.NamingRules", "SA1300:Element should begin with upper-case letter", Justification = "DTO and ViewModel naming conventions are industry standard")]

// Suppress unused parameter warnings for event handlers and commands
[assembly: SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Event handlers and command parameters may be unused but are required by interface")]

// Allow underscore prefixes for private fields (common pattern)
[assembly: SuppressMessage("StyleCop.CSharp.NamingRules", "SA1309:Field names should not begin with underscore", Justification = "Private field naming convention with underscore is widely accepted")]

// Suppress some SonarQube rules that are not applicable for educational projects
[assembly: SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "Educational project may contain commented examples")]
[assembly: SuppressMessage("Minor Code Smell", "S3168:Return 'Task' instead", Justification = "Educational project - async void for event handlers is acceptable")]
[assembly: SuppressMessage("Minor Code Smell", "S4144:Update this method so that its implementation is not identical", Justification = "Educational project - similar methods may be acceptable for learning")]
[assembly: SuppressMessage("Minor Code Smell", "S2325:Make property a static property", Justification = "Educational project - properties may not need to be static")]
[assembly: SuppressMessage("Minor Code Smell", "S1135:Complete the task associated to this 'TODO' comment", Justification = "Educational project - TODO comments are for learning purposes")]

// Suppress Avalonia-specific analyzer warnings
[assembly: SuppressMessage("Avalonia.Analyzers", "AVLN2000", Justification = "Avalonia XAML parsing handled at runtime")]

// Allow common patterns in educational code
[assembly: SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1200:Using directives should be placed correctly", Justification = "Global usings used for simplicity")]
[assembly: SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1208:System using directives should be placed before other using directives", Justification = "Global usings handle ordering")]
