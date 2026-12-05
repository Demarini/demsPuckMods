using UnityEngine.UIElements;

public class FieldSeed<T>
{
	private readonly BaseField<T> field;

	private bool isTouched;

	public FieldSeed(BaseField<T> field)
	{
		this.field = field;
		field.RegisterValueChangedCallback(OnFieldChanged);
	}

	public void Seed(T value)
	{
		if (!isTouched && !UIUtils.IsBeingEdited(field))
		{
			field.SetValueWithoutNotify(value);
		}
	}

	public void Reset()
	{
		isTouched = false;
	}

	private void OnFieldChanged(ChangeEvent<T> changeEvent)
	{
		isTouched = true;
	}
}
