Library::declare("std.test", "1.0.0");
Library::requires("std.class", "1.0");     // Str::eq, Fn::call
Library::provides("Assert Test");
Library::files("test.cs");
