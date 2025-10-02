public class MainProgram
{
    public static void main(String[] args)
    {

        try
        {
            SequenialFile<Satellite> file = new SequentialFile<Satellite>("dataSAT.csv", separator: ",");
            sf.skip();
            while (file.isEndOfFile())
            {
                Satellite sat = new Satellite();
                sf.read(sat);
                if (sat.getMeanMonitor() >= 10)
                {
                    system.out.println(sat);
                }


            }
            sf.close();
        }
        catch (FileNotFoundException e)
        {
            e.printStackTrace();
        }

    }
