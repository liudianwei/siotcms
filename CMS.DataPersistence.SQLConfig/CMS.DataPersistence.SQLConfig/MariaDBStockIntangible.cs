namespace CMS.DataPersistence.SQLConfig;

public class MariaDBStockIntangible : MySqlStockIntangible
{
	public new static readonly MariaDBStockIntangible Default = new MariaDBStockIntangible();

	public override string EngineCode => "mariadb";
}
