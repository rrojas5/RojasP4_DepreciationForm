namespace DepreciationForm
{
    /// <summary>
    /// Represents an asset with double-declining balance depreciation calculation
    /// Inherits from DepreciationStraightLine and overrides the Calc() method
    /// </summary>
    public class DepreciationDoubleDeclining : DepreciationStraightLine
    {
        /// <summary>
        /// Calculates depreciation using double-declining balance method
        /// Formula: 2 * straight-line rate * book value at beginning of year
        /// Depreciation stops when book value reaches salvage/end value
        /// </summary>
        protected override void Calc()
        {
            // Avoid division by zero
            if (LifeYears <= 0)
            {
                AnnualDepreciation = 0;
                CurrentValue = StartValue;
                return;
            }

            // Calculate the straight-line rate
            decimal straightLineRate = 1.0m / LifeYears;

            // Double-declining rate is 2x the straight-line rate
            decimal doubleDecliningRate = 2 * straightLineRate;

            // Calculate years elapsed since added to inventory
            DateTime currentDate = DateTime.Now;
            if (currentDate > DateOutInventory)
            {
                currentDate = DateOutInventory;
            }

            double yearsElapsed = (currentDate - DateInInventory).TotalDays / 365.25;
            if (yearsElapsed < 0) yearsElapsed = 0;

            // Calculate depreciation year by year using double-declining balance
            decimal bookValue = StartValue;
            decimal totalDepreciation = 0;
            int fullYears = (int)yearsElapsed;
            decimal partialYear = (decimal)(yearsElapsed - fullYears);

            // Process full years
            for (int year = 0; year < fullYears; year++)
            {
                // Calculate depreciation for this year
                decimal yearlyDepreciation = bookValue * doubleDecliningRate;

                // Check if depreciation would take us below end value
                if (bookValue - yearlyDepreciation < EndValue)
                {
                    // Only depreciate down to end value
                    yearlyDepreciation = bookValue - EndValue;
                    totalDepreciation += yearlyDepreciation;
                    bookValue = EndValue;
                    break;
                }

                totalDepreciation += yearlyDepreciation;
                bookValue -= yearlyDepreciation;
            }

            // Process partial year if not already at end value
            if (partialYear > 0 && bookValue > EndValue)
            {
                decimal yearlyDepreciation = bookValue * doubleDecliningRate * partialYear;

                // Check if depreciation would take us below end value
                if (bookValue - yearlyDepreciation < EndValue)
                {
                    yearlyDepreciation = bookValue - EndValue;
                }

                totalDepreciation += yearlyDepreciation;
                bookValue -= yearlyDepreciation;
            }

            // Set the annual depreciation (average per year)
            if (yearsElapsed > 0)
            {
                AnnualDepreciation = totalDepreciation / (decimal)yearsElapsed;
            }
            else
            {
                AnnualDepreciation = 0;
            }

            // Set current value, ensuring it doesn't go below end value
            CurrentValue = bookValue;
        }

        /// <summary>
        /// Returns a formatted string representation of the asset
        /// </summary>
        public override string ToString()
        {
            return $"{Title} - Start: {StartValue:C}, End: {EndValue:C}, Life: {LifeYears} years, Type: Double-Declining Balance";
        }
    }
}
