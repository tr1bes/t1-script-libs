// helpdoc.cs  -  the function descriptions std.help shows for lib.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("lib", "The import system");
Help::add("lib", "import", "import(\"library\")", "Load a library. Returns 1 if it is loaded, 0 if it could not be.");
Help::line("import(\"std.map\");");
Help::add("lib", "Library::isLoaded", "Library::isLoaded(\"library\")", "1 if the library is loaded.");
Help::line("if (Library::isLoaded(\"std.map\")) { echo(\"have maps\"); }");
Help::add("lib", "Library::version", "Library::version(\"library\")", "The version text of a loaded library.");
Help::line("echo(Library::version(\"std.class\"));");
Help::add("lib", "Library::list", "Library::list()", "Print every loaded library and its version.");
Help::line("Library::list();");
Help::add("lib", "Library::reload", "Library::reload(\"library\")", "Run a library's files again after you edit them.");
Help::line("Library::reload(\"std.map\");");
Help::add("lib", "Library::path", "Library::path(\"folder\")", "Add a folder to search for libraries. libs\\\\ is already there.");
Help::line("Library::path(\"mylibs\\\\\");");
Help::add("lib", "Library::declare", "Library::declare(\"name\", \"1.0.0\")", "In your own library's library.cs: give it a name and version.");
Help::add("lib", "Library::requires", "Library::requires(\"other\", \"1.0\")", "In library.cs: load another library first. The version is optional.");
Help::add("lib", "Library::provides", "Library::provides(\"Namespace\")", "In library.cs: say which Name:: prefixes your code defines, so clashes are reported.");
Help::add("lib", "Library::files", "Library::files(\"a.cs b.cs\")", "In library.cs: the script files to load, in order. No spaces in file names.");
