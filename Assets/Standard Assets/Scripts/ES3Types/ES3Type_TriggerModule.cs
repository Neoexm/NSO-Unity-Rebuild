using UnityEngine;
using UnityEngine.Scripting;

namespace ES3Types
{
	[Preserve]
	[ES3Properties(new string[]
	{
		"enabled",
		"inside",
		"outside",
		"enter",
		"exit",
		"radiusScale"
	})]
	public class ES3Type_TriggerModule : ES3Type
	{
		public static ES3Type Instance;

		public ES3Type_TriggerModule()
			: base(typeof(ParticleSystem.TriggerModule))
		{
			Instance = this;
		}

		public override void Write(object obj, ES3Writer writer)
		{
			ParticleSystem.TriggerModule triggerModule = (ParticleSystem.TriggerModule)obj;
			writer.WriteProperty("enabled", triggerModule.enabled, ES3Type_bool.Instance);
			writer.WriteProperty("inside", triggerModule.inside);
			writer.WriteProperty("outside", triggerModule.outside);
			writer.WriteProperty("enter", triggerModule.enter);
			writer.WriteProperty("exit", triggerModule.exit);
			writer.WriteProperty("radiusScale", triggerModule.radiusScale, ES3Type_float.Instance);
		}

		public override object Read<T>(ES3Reader reader)
		{
			ParticleSystem.TriggerModule triggerModule = default(ParticleSystem.TriggerModule);
			ReadInto<T>(reader, triggerModule);
			return triggerModule;
		}

		public override void ReadInto<T>(ES3Reader reader, object obj)
		{
			ParticleSystem.TriggerModule triggerModule = (ParticleSystem.TriggerModule)obj;
			string a;
			while ((a = reader.ReadPropertyName()) != null)
			{
				if (!(a == "enabled"))
				{
					if (!(a == "inside"))
					{
						if (!(a == "outside"))
						{
							if (!(a == "enter"))
							{
								if (!(a == "exit"))
								{
									if (a == "radiusScale")
									{
										triggerModule.radiusScale = reader.Read<float>(ES3Type_float.Instance);
									}
									else
									{
										reader.Skip();
									}
								}
								else
								{
									triggerModule.exit = reader.Read<ParticleSystemOverlapAction>();
								}
							}
							else
							{
								triggerModule.enter = reader.Read<ParticleSystemOverlapAction>();
							}
						}
						else
						{
							triggerModule.outside = reader.Read<ParticleSystemOverlapAction>();
						}
					}
					else
					{
						triggerModule.inside = reader.Read<ParticleSystemOverlapAction>();
					}
				}
				else
				{
					triggerModule.enabled = reader.Read<bool>(ES3Type_bool.Instance);
				}
			}
		}
	}
}
