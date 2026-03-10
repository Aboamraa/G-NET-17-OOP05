namespace Session_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P1 Q1
            /*
                An interface in C# is a contract that defines signature of methods and properties that class implement
                it does not contain implementation except for default functions
            

                to prevent tight coupling
                
                Benefits interfaces:
                    1. Abstraction
                    2. Polymorphism
                    3. Testability
             */
            #endregion
            #region P1 Q2
            /*
               a) The class implements both Interfaces and both has the same function signature and name (so implementing it only once means both will behave the same)
               b) By Implementing the method explicitly (Explicit Interface Implementation) by specifying the interface name before the method name (e.g. void IEnglishSpeaker.Greet() and void IArabicSpeaker.Greet())
               c) No, we cannot because the method is implemented explicitly To call each version we need to cast the Translator object to the interface type or use Interface reference type
             */
            #endregion
            #region P1 Q3
            /*              
              Shallow Copy: 
                  shallow copy create a new object but copies the references of the fields
                  means that both the original and the copied object point to the same memory location for reference-type fields
                  its risky because changes made to the reference-type fields in one object will affect the other object

               Deep Copy:
                  deep copy create a new object and also creates new copies of the reference-type fields
                  so the original and the copied object are completely independent of each other
             */
            #endregion
            #region P1 Q4
            /*
                Dev - Testing
                QA - Testing
             */
            #endregion
        }
    }
}
