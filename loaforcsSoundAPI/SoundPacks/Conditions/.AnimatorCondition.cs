using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using loaforcsSoundAPI.Core.Data;
using loaforcsSoundAPI.SoundPacks.Data;
using loaforcsSoundAPI.SoundPacks.Data.Conditions;
using UnityEngine;

namespace loaforcsSoundAPI.SoundPacks.Conditions;

public abstract class AnimatorCondition<TContext> : Condition<TContext> where TContext : IContext {
    /// <summary>
    /// Name of the <c>Animator</c> parameter to evaluate.
    /// </summary>
    public AnimatorHashReference Parameter { get; private set; }

    /// <summary>
    /// Type of the <c>Animator</c> parameter to evaluate.
    /// </summary>
    public AnimatorParamType ParameterType { get; private set; }

    /// <summary>
    /// Value of the <c>Animator</c> parameter to evaluate, of any (valid) type.
    /// </summary>
    public string Value { get; private set; }
    [NonSerialized] protected bool _value;

    /// <summary>
    /// Floating value range operator, used if parameter type is <c>AnimatorParamType.Float</c>.
    /// </summary>
    [field: NonSerialized]
    public RangeOperator<float> FloatRange { get; private set; }
    static readonly RangeOperator<float> _floatRange = new(float.NegativeInfinity, float.PositiveInfinity);

    /// <summary>
    /// Integer value range operator, used if parameter type is <c>AnimatorParamType.Integer</c>.
    /// </summary>
    [field: NonSerialized]
    public RangeOperator<int> IntRange { get; private set; }
    static readonly RangeOperator<int> _intRange = new(int.MinValue, int.MaxValue);

    /// <inheritdoc/>
    public override bool Evaluate(IContext context) {
        if(context is not TContext type) return EvaluateFallback(context); // mismatching context, use fallback

        return EvaluateWithContext(type);
    }

    /// <inheritdoc/>
    public override bool EvaluateWithContext(TContext context) {
        if(!TryGetAnimator(out Animator animator, context)) return false;

        switch(ParameterType) {
            case AnimatorParamType.Bool or AnimatorParamType.Trigger:
                if(animator.GetBool(Parameter) == _value) return true;
                break;
            case AnimatorParamType.Float:
                if(FloatRange.EvaluateRange(animator.GetFloat(Parameter))) return true;
                break;
            case AnimatorParamType.Integer:
                if(IntRange.EvaluateRange(animator.GetInteger(Parameter))) return true;
                break;
            case AnimatorParamType.None:
            default:
                break;
        }

        return false;
    }

    /// <inheritdoc/>
    public override List<IValidatable.ValidationResult> Validate() {
        List<IValidatable.ValidationResult> results = base.Validate();

        if(string.IsNullOrEmpty(Value)) {
            results.Add(
                new IValidatable.ValidationResult(IValidatable.ResultType.FAIL, $"Value field for one '{GetType()}' in SoundPack '{Pack.Name}' is empty or missing!")
            );
        }

        switch(ParameterType) {
            case AnimatorParamType.Bool or AnimatorParamType.Trigger:
                if(!bool.TryParse(Value, out _value)) {
                    results.Add(
                        new IValidatable.ValidationResult(IValidatable.ResultType.FAIL, $"Value field '{Value}' for one '{GetType()}' in SoundPack '{Pack.Name}' failed to parse as a boolean!")
                    );
                }
                break;
            case AnimatorParamType.Float:
                FloatRange = new RangeOperator<float>(Value, bounds: _floatRange);
                results.AddRange(FloatRange.Validate());
                break;
            case AnimatorParamType.Integer:
                IntRange = new RangeOperator<int>(Value, bounds: _intRange);
                results.AddRange(IntRange.Validate());
                break;
            case AnimatorParamType.None:
            default:
                results.Add(
                    new IValidatable.ValidationResult(IValidatable.ResultType.FAIL, $"ParameterType field for one '{GetType()}' in SoundPack '{Pack.Name}' is empty or missing!")
                );
                break;
        }

        return results;
    }

    /// <summary>
    ///     Attempt to obtain the specific <c>Animator</c> instance this <c>Condition</c> should use to evaluate.
    /// </summary>
    /// <param name="animator"><c>Animator</c> instance to evaluate with.</param>
	/// <param name="context">Any possible context.</param>
    /// <returns>Whether an <c>Animator</c> was successfully obtained or not.</returns>
    protected bool TryGetAnimator(out Animator animator, IContext context) {
        animator = null;
        return (context is TContext contextWithType) && TryGetAnimator(out animator, contextWithType);
    }

    /// <summary>
    ///     Attempt to obtain the specific <c>Animator</c> instance this <c>Condition</c> should use to evaluate.
    /// </summary>
    /// <param name="animator"><c>Animator</c> instance to evaluate with.</param>
    /// <param name="context">Context of type <typeparamref name="TContext"/> to check.</param>
    /// <returns>Whether an <c>Animator</c> was successfully obtained or not.</returns>
    protected abstract bool TryGetAnimator(out Animator animator, TContext context);
}

public enum AnimatorParamType : byte {
    None,
    Bool,
    Float,
    Integer,
    Trigger
}