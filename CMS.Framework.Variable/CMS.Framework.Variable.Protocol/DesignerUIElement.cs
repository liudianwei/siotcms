using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CMS.Framework.Variable.Protocol;

public class DesignerUIElement : Element
{
	private Element_SelectValue _selectValue;

	private JObject _obj;

	public new List<Element_SelectValue>? selectValues { get; set; }

	public new Element_SelectValue? selectValue
	{
		get
		{
			return _selectValue;
		}
		set
		{
			_selectValue = value;
		}
	}

	public string DisplayAddress { get; set; }

	public string? value => valueRule.defaultValue;

	public DesignerUIElement()
	{
	}

	public DesignerUIElement(Element element, JObject obj)
	{
		_obj = obj;
		key = element.key;
		name = element.name;
		type = element.type;
		systemType = element.systemType;
		if (element.valueRule != null)
		{
			valueRule = JsonConvert.DeserializeObject<ValueRule>(JsonConvert.SerializeObject(element.valueRule));
		}
		DisplayAddress = TryGetValue("displayAddress")?.ToString();
		Overwrite(_obj);
	}

	public JToken TryGetValue(string property)
	{
		if (_obj.TryGetValue(property, out JToken result))
		{
			return result;
		}
		return null;
	}
}
