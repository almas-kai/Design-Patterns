using TemplateMethod;

DataImporter csv = new CsvImporter();
DataImporter json = new JsonImporter();

csv.Import("apple, banana, cherry");
csv.Import("apple");
json.Import("[\"red\", \"green\"]");
json.Import("[]");
