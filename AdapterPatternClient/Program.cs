using AdapterPattern;

//var detector = new Detector(new MercuryThermometer());

//Console.WriteLine(detector.Detect());
//Console.WriteLine(detector.Detect());
//Console.WriteLine(detector.Detect());
//Console.WriteLine(detector.Detect());
//Console.WriteLine(detector.Detect());

var detector = new Detector(new InternetThermometerAdapter(new InternetThermometer()));
Console.WriteLine(detector.Detect());