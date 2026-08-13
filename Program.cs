using LanguageExt;
using static LanguageExt.Prelude;
using LanguageExtPlayground;
using System.Linq;

static Option<int> TryParseNumer(string number)
{
    return int.TryParse(number, out var num)
        ? Some(num)
        : None;
}

var result = TryParseNumer("59");

result.Match(
    Some: x => Console.WriteLine($"Value of result is Some: {x}"),
    None: () => Console.WriteLine("Value of result is None"));

string? postCode = null;

var p = Optional(postCode);
var p2= postCode.ToOption();

p2.Match(
    Some: x => Console.WriteLine($"postCode is Some: {x}"),
    None: () => Console.WriteLine("postCode is None"));

int? nhsNumber = 33828;

var nhs = Optional(nhsNumber);

nhs.Match(
    Some: x => Console.WriteLine($"nhsNumber is Some: {x}"),
    None: () => Console.WriteLine("nhsNumber is None"));

static Validation<Error, int> ValidateHealthcareNumber(string healthcareNum)
{
    return int.TryParse(healthcareNum, out var result)
        ? result
        : new Error("Invalid healthcare number");
}

var validHealthcareNumber = ValidateHealthcareNumber("gdd");

validHealthcareNumber.Match(
    Succ: x => Console.WriteLine(x),
    Fail: e => Console.WriteLine(e.Head.Message)); // Head is needed since Validation can return
                                                   // multiple errors

static Either<Error, Person> ValidatePersonId(bool hasId)
{
    if(!hasId)
    {
        return new Error("Person id is invalid");
    }

    return new Person(1337, "Adam");
}

var valid = ValidatePersonId(false);

valid.Match(
    Right: r => Console.WriteLine(r),
    Left: l => Console.WriteLine(l.Message));

List<Person> persons = new List<Person>();

persons.Add(new Person(13323, "Iida"));
persons.Add(new Person(13327, "Loki"));

var names = persons.Select(p => p.Name).ToList();

foreach (var item in names)
{
    Console.WriteLine(item);
}

var namesFiltered = persons.Select(p => p).Where(p => p.Name.Contains('L'));

foreach (var item in namesFiltered)
{
    Console.WriteLine(item);
}

Option<int> x = Some(10);
Option<int> y = Some(20);

var resultu =
    from a in x
    from b in y
    select a + b;


