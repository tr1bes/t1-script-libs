Library::declare("demo.c", "1.0.0");
Library::requires("demo.d", "1.0");     // c needs d, and d needs nothing: fine
Library::provides("DemoC");
