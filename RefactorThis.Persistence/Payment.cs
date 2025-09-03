namespace RefactorThis.Persistence
{
	public class Payment
	{
		public decimal Amount { get; set; }
        //Make Reference non-nullable
        public string Reference { get; set; } = string.Empty;

    }
}