
namespace BlImplementation
{
    internal class QuestionImplenentation : IQuestion
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;
        public int Create(BO.Question question)
        {
         int  questionId = _dal.Question.Create(question);

            foreach (var item in question.Answers)
            {
                
                _dal.Answer.Create(item);
               if (item.IsCorrect)
                {
             _dal.Question.Update( question);
                }
            }
            return questionId;
        }





        public void Delete(int questionId)
        {
            _dal.Question.Delete(questionId);
        }

        public BO.Question? Read(int questionId)
        {
           
        }

        public IEnumerable<BO.Question> ReadAll(Func<BO.Question, bool>? predicate = null)
        {
            return _dal.Question.ReadAll(predicate);
        }

        public void Update(BO.Question question)
        {
            _dal.Question.Update(question);
        }
    }
}
