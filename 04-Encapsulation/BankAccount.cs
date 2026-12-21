namespace _04_Encapsulation
{
    public class BankAccount
    {
        #region variables
        private int CurrentBalance;
        #endregion

        #region Properties
        public int Deposit
        {
            get
            {
                return CurrentBalance;
            }
            set
            {
                CurrentBalance += value;
            }
        }
        #endregion

        #region 
        public BankAccount(int intialAmount)
        {
            CurrentBalance = intialAmount;
        }
        #endregion
    }
}
