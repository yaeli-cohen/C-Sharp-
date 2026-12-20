using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Collections;

namespace BO
{
    internal class Tools
    {
        /// <summary>
        /// יוצר מחרוזת המייצגת את כל התכונות של אובייקט, כולל אוספים ותכונות מקוננות
        /// </summary>
        public static String ToStringProperty<T>(T obj)
        {
            if (obj == null)
                return "null";

            StringBuilder result = new StringBuilder();
            ExploreProperties(obj, result, 0);
            return result.ToString();
        }

        /// <summary>
        /// מחקור רקורסיבי של תכונות עם תמיכה בעומקים ואוספים
        /// </summary>
        private static void ExploreProperties(object obj, StringBuilder result, int depth)
        {
            if (obj == null)
                return;

            string indent = new string('\t', depth);
            Type objType = obj.GetType();

            // טיפול באוספים (IEnumerable)
            if (obj is IEnumerable enumerable && !(obj is string))
            {
                int itemIndex = 0;
                foreach (var item in enumerable)
                {
                    if (item != null)
                    {
                        result.AppendLine($"{indent}[{itemIndex}]:");
                        ExploreProperties(item, result, depth + 1);
                    }
                    itemIndex++;
                }
                return;
            }

            // טיפול בתכונות רגילות
            var properties = objType.GetProperties(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            foreach (PropertyInfo property in properties)
            {
                try
                {
                    object value = property.GetValue(obj);

                    // טיפול בערכים null
                    if (value == null)
                    {
                        result.AppendLine($"{indent}{property.Name}: null");
                        continue;
                    }

                    Type valueType = value.GetType();

                    // טיפול באוספים
                    if (value is IEnumerable collection && !(value is string))
                    {
                        result.AppendLine($"{indent}{property.Name}:");
                        int itemIndex = 0;
                        foreach (var item in collection)
                        {
                            if (item != null)
                            {
                                result.AppendLine($"{indent}\t[{itemIndex}]:");
                                ExploreProperties(item, result, depth + 2);
                            }
                            itemIndex++;
                        }
                    }
                    // טיפול בטיפוסים פרימיטיביים ו-String
                    else if (valueType.IsPrimitive || valueType == typeof(string) || valueType == typeof(DateTime) || valueType == typeof(decimal))
                    {
                        result.AppendLine($"{indent}{property.Name}: {value}");
                    }
                    // טיפול בתכונות מורכבות (מקוננות)
                    else if (!valueType.Namespace.StartsWith("System"))
                    {
                        result.AppendLine($"{indent}{property.Name}:");
                        ExploreProperties(value, result, depth + 1);
                    }
                    else
                    {
                        result.AppendLine($"{indent}{property.Name}: {value}");
                    }
                }
                catch (Exception ex)
                {
                    result.AppendLine($"{indent}{property.Name}: [Error: {ex.Message}]");
                }
            }
        }

        /// <summary>
        /// Override של ToString שמשתמש ב-ToStringProperty
        /// </summary>
        public override string ToString()
        {
            return ToStringProperty(this);
        }


        ///////////////////
        ///
        public static BO.Answer ConvertAnswerToBO(DO.Answer a)
        {
            return new BO.Answer()
            {
                AnswerId = a.AnswerId,
                QuestionId = a.QuestionId,
                AnswerContent = a.AnswerContent,
                //CorrectAns = a.CorrectAns
            };

        }

        public static DO.Answer ConvertAnswerToDO(BO.Answer a)
        {
            return new DO.Answer()
            {
                AnswerId = a.AnswerId,
                QuestionId = a.QuestionId,
                AnswerContent = a.AnswerContent,
                //CorrectAns = a.CorrectAns
            };
        }
        public static BO.Student ConvertStudentToBO(DO.Student s)
        {
            return new BO.Student()
            {
                StudentId = s.StudentId,
                StudentName = s.StudentName,
                TestId = s.TestId,
                Mark = s.Mark
            };

        }
       

        public static DO.Student ConvertStudentToDO(BO.Student s)
        {
            return new DO.Student()
            {
                StudentId = s.StudentId,
                StudentName = s.StudentName,
                TestId = s.TestId,
                Mark = s.Mark
            };
        }

        public static BO.Test ConvertTestToBO(DO.Test t)
        {
            return new BO.Test()
            {
                TestId = t.TestId,
                Subject = (BO.TestSubject)t.Subject,
                TestDate = t.TestDate,
                AmountQuestion = t.AmountQuestion
            };
        }

        public static DO.Test ConvertTestToDO(BO.Test t)
        {
            return new DO.Test()
            {
                TestId = t.TestId,
                Subject = (DO.TestSubject)t.Subject,
                TestDate = t.TestDate,
                AmountQuestion = t.AmountQuestion
            };
        }

        public static BO.Question ConvertQuestionToBO(DO.Question q)
        {
            return new BO.Question()
            {
                QuestionId = q.QuestionId,
                DO.TestSubject Subject = (BO.TestSubject)q.Subject,
                QuestionContent = q.QuestionContent,
                RightAns = q.RightAns
            };
        }
    }
}
   
