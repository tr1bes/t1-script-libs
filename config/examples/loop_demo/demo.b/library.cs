Library::declare("demo.b", "1.0.0");
Library::requires("demo.a", "1.0");     // ... and b needs a: a loop
Library::provides("DemoB");
