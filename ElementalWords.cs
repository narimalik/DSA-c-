using System;
using System.Text;



namespace Tests
{
    public class ElementalWords
    {

        List<List<string>> finalResults = new List<List<string>>();

        List<string> currentSearch = new List<string>();

        
        public Dictionary<string, string> wordsList;
        
        public ElementalWords(Storage storage)
        {
           wordsList = storage.elementsWordsList;
        }






       public void getCombinations(string word, Dictionary<string, string> elementList, int searchFrom)
        {
            
            // Goal
            if( searchFrom == word.Length )
                {            
                    this.finalResults.Add( new List<string>(this.currentSearch) );                                            
                }

                for(int i=1; i<=3 && i+searchFrom <= word.Length; i++)  /// Because maximum elemetn lenght is 3.
                {
                    // Condition
                    string searchSubString = word.Substring(searchFrom, i);   
                    // Environment.Exit(0);        
                    if( elementList.ContainsKey(searchSubString))
                    {            
                        this.currentSearch.Add( $" {elementList[searchSubString]} ({char.ToUpper(searchSubString[0])}{searchSubString.Substring(1)}) "  );
                        getCombinations(word, elementList, searchFrom+i);
                        this.currentSearch.RemoveAt(this.currentSearch.Count - 1);         
                    }
                }
                    /// return this.finalResults;
            }





            public void InitiateProcess()
            {
                
                /// Take word input from user
                Console.WriteLine("");
                Console.Write("Please enter your word!...");
                string word = Console.ReadLine();

             //   List<List<string>> finalResults = new List<List<string>>();

                this.getCombinations(word, this.wordsList, 0);


                if( this.finalResults.Count() > 0  ){
                    Console.WriteLine("");    
                    Console.WriteLine("#######################################################################################");    
                    Console.WriteLine("");    

                    foreach(var listItems in this.finalResults)
                    {
                        Console.WriteLine("");    
                        Console.WriteLine( string.Join(',', listItems) );   
                    }

                    Console.WriteLine("");    
                    Console.WriteLine("#######################################################################################");    
                    Console.WriteLine("");    
                }






            }

            
        
    }  // class 

}
