// Disables parallel test execution across the entire assembly.
// This is required because Forest.Forests is a shared static List<Forest> that is
// modified by Map's constructor (ForestGenerator). Running tests in parallel causes
// "Collection was modified" exceptions whenever one test iterates the list while
// another test's Map constructor is adding to it concurrently.
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
