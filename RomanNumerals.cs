using System;
using System.Text;



namespace Tests
{
    public class RomanNumerals
    {

        

        List<string> result = new List<string>();

        List<string> currentSearch = new List<string>();

        
        public Dictionary<char, int> romanNumeralsList;
        
        public RomanNumerals(Storage storage)
        {
           this.romanNumeralsList = storage.romanNumeralsList;
        }

        public void InitiateProcess(){
            Console.WriteLine("Please enter a number between 1-3999: ");
            string numberInput = Console.ReadLine();
            this.getCombinations(int.Parse(numberInput));   
            this.showOutput();

        }


       public void getCombinations(int number)
        {

            try
            {
                if( number < 0 || number > 3999)
                {
                    throw new Exception("Number should be between 0-3999");
                }


                /// Conver Dictionary into List.
                var DicToList = new List<KeyValuePair<char,int>>(this.romanNumeralsList.Reverse());
                        
                for(int i=0; i<DicToList.Count; i++)
                {
                    var item = DicToList[i];   // Recursive on all values of the Roman List.          
                    while(number >= item.Value){
                        // check for 9th and 4rth value
                        string stringNumber = number.ToString();
                        int firstDigit = int.Parse(stringNumber[0].ToString());                    

                        if( firstDigit == 9 )
                        {
                            int calucuationValue =  item.Value + ( DicToList[i+1].Value * 4 ); // 
                            this.result.Add( DicToList[i+1].Key.ToString() + DicToList[i-1].Key.ToString() );
                            number -= calucuationValue;
                            continue;
                        }
                        if( firstDigit == 4)
                        {
                            int calucuationValue =  DicToList[i].Value * 4; // 
                            this.result.Add( DicToList[i].Key.ToString() + DicToList[i-1].Key.ToString() );
                            number -= calucuationValue;
                            continue;
                        }
                        
                        this.result.Add( item.Key.ToString() );
                        number -= item.Value;
                    
                    } //while loop
                    
                } // For Loop

            } catch(Exception e)
            {
                Console.WriteLine($"{e}");

            }

            // Console.WriteLine(string.Join("",result));
            
           
        }


        public void showOutput()
        {

             Console.WriteLine(string.Join("",this.result));
            
        }

            
        
    }  // class 

}
