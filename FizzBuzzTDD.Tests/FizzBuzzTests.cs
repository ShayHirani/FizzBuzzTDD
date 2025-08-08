using FizzBuzzTDD.App;

namespace FizzBuzzTDD.Tests
{
    public class FizzBuzzTests
    {
        [Test]
        public void ReturnsNumber_WhenNotDivisibleBy3Or5()
        {
            var fizzBuzz = new FizzBuzz();
            Assert.That(fizzBuzz.GetValue(1), Is.EqualTo("1"));
        }

        [Test]
        public void ReturnsFizz_WhenDivisibleBy3()
        {
            var fizzBuzz = new FizzBuzz();
            Assert.That(fizzBuzz.GetValue(3), Is.EqualTo("Fizz"));
        }

        [Test]
        public void ReturnsBuzz_WhenDivisibleBy5()
        {
            var fizzBuzz = new FizzBuzz();
            Assert.That(fizzBuzz.GetValue(5), Is.EqualTo("Buzz"));
        }

        [Test]
        public void ReturnsFizzBuzz_WhenDivisibleBy3And5()
        {
            var fizzBuzz = new FizzBuzz();
            Assert.That(fizzBuzz.GetValue(15), Is.EqualTo("FizzBuzz"));
        }

    }
}
