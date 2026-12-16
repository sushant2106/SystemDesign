using ServiceContracts;


namespace Services;

public class CitiesService : ICitiesService,IDisposable
{
    private List<string> _cities;
    
    private Guid _serviceInstancId;
    public Guid ServiceInstanceId {
        get
        {
            return _serviceInstancId;
        }
        
    }

    

    public CitiesService()
    {   
        _serviceInstancId=Guid.NewGuid();
        
        _cities=new List<string>()
        {
          "London","Paris","Tokyo","Rome" 
        };


    }


    public List<string> GetCities()
    {
        return _cities;
    }

    public void Dispose()
    {
        
        
    }
}