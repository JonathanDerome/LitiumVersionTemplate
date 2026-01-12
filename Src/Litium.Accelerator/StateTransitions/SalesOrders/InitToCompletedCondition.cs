using Litium.Sales;
using Litium.StateTransitions;
using Litium.Validations;

namespace Litium.Accelerator.StateTransitions.SalesOrders
{
    public class InitToCompletedCondition : StateTransitionValidationRule<SalesOrder>
    {
        public override string FromState => OrderState.Init;

        public override string ToState => OrderState.Completed;

        // Skip validation if the order is imported.
        public override bool ShouldSkipValidation(SalesOrder entity)
        {
            return entity.Imported;
        }

        public override ValidationResult Validate(SalesOrder entity)
        {
            // Add your own buissnisslogic validation for init to completed transition.
            return new ValidationResult();
        }
    }
}
