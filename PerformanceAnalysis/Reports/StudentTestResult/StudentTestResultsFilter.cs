namespace PerformanceAnalysis.Reports.StudentTestResult
{
    /// <summary>
    /// Фильтры для отчёта "Результаты тестов конкретного студента"
    /// </summary>
    public class StudentTestResultsFilter
    {
        /// <summary>
        /// ID студента (обязательный параметр). Если не указан, берётся из токена/cookie для студентов
        /// </summary>
        public int? StudentId { get; set; }
    }
}
