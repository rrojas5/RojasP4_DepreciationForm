namespace DepreciationForm
{
    /// <summary>
    /// Represents an asset with straight-line depreciation calculation
    /// </summary>
    public class DepreciationStraightLine
    {
        // Private fields to store property values
        private string _title = string.Empty;
        private DateTime _dateInInventory;
        private DateTime _dateOutInventory;
        private decimal _startValue;
        private decimal _endValue;
        private int _lifeYears;
        private decimal _annualDepreciation;
        private decimal _currentValue;

        /// <summary>
        /// Title/name of the asset
        /// </summary>
        public string Title
        {
            get { return _title; }
            set
            {
                _title = value;
                Calc();
            }
        }

        /// <summary>
        /// Date the asset was added to inventory
        /// </summary>
        public DateTime DateInInventory
        {
            get { return _dateInInventory; }
            set
            {
                _dateInInventory = value;
                Calc();
            }
        }

        /// <summary>
        /// Date the asset was removed from inventory
        /// </summary>
        public DateTime DateOutInventory
        {
            get { return _dateOutInventory; }
            set
            {
                _dateOutInventory = value;
                Calc();
            }
        }

        /// <summary>
        /// Initial value of the asset
        /// </summary>
        public decimal StartValue
        {
            get { return _startValue; }
            set
            {
                _startValue = value;
                Calc();
            }
        }

        /// <summary>
        /// Salvage/residual value at end of life
        /// </summary>
        public decimal EndValue
        {
            get { return _endValue; }
            set
            {
                _endValue = value;
                Calc();
            }
        }

        /// <summary>
        /// Useful life of the asset in years
        /// </summary>
        public int LifeYears
        {
            get { return _lifeYears; }
            set
            {
                _lifeYears = value;
                Calc();
            }
        }

        /// <summary>
        /// Annual depreciation amount
        /// </summary>
        public decimal AnnualDepreciation
        {
            get { return _annualDepreciation; }
            protected set { _annualDepreciation = value; }
        }

        /// <summary>
        /// Current book value of the asset
        /// </summary>
        public decimal CurrentValue
        {
            get { return _currentValue; }
            protected set
            {
                // Ensure current value never goes below end value
                _currentValue = value < _endValue ? _endValue : value;
            }
        }

        /// <summary>
        /// Calculates straight-line depreciation
        /// Formula: (StartValue - EndValue) / LifeYears
        /// </summary>
        protected virtual void Calc()
        {
            // Avoid division by zero
            if (_lifeYears <= 0)
            {
                _annualDepreciation = 0;
                _currentValue = _startValue;
                return;
            }

            // Calculate annual depreciation using straight-line method
            _annualDepreciation = (_startValue - _endValue) / _lifeYears;

            // Calculate years elapsed since added to inventory
            DateTime currentDate = DateTime.Now;
            if (currentDate > _dateOutInventory)
            {
                currentDate = _dateOutInventory;
            }

            double yearsElapsed = (currentDate - _dateInInventory).TotalDays / 365.25;
            if (yearsElapsed < 0) yearsElapsed = 0;

            // Calculate current value
            decimal depreciationToDate = _annualDepreciation * (decimal)yearsElapsed;
            _currentValue = _startValue - depreciationToDate;

            // Ensure current value doesn't go below end value
            if (_currentValue < _endValue)
            {
                _currentValue = _endValue;
            }
        }

        /// <summary>
        /// Returns a formatted string representation of the asset
        /// </summary>
        public override string ToString()
        {
            return $"{_title} - Start: {_startValue:C}, End: {_endValue:C}, Life: {_lifeYears} years, Type: Straight-Line";
        }
    }
}
