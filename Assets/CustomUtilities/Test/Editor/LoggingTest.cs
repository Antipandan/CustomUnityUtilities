using NUnit.Framework;
using UnityEditor.Build;
using UnityEngine.TestTools;
using UnityEngine;

namespace CustomUtility
{
    public class LoggingTest
    {
        public const string message = "Message";
        
        [Test, Order((int)ErrorSeverity.None)]
        public void LogNoneSeverity()
        {
            LogTest(message, ErrorSeverity.None);
        }

        [Test, Order((int)ErrorSeverity.Warning)]
        public void LogWarningSeverity()
        {
            LogTest(message, ErrorSeverity.Warning);
        }

        [Test, Order((int)ErrorSeverity.Error)]
        public void LogErrorSeverity()
        {
            LogTest(message, ErrorSeverity.Error);
        }

        [Test, Order((int)ErrorSeverity.ScenePivotal)]
        public void LogErrorPivotalSeverity()
        {
            LogTest(message, ErrorSeverity.ScenePivotal);
        }

        [Test, Order((int)ErrorSeverity.FatalError)]
        public void LogFatalErrorSeverity()
        {
            Assert.Throws<BuildFailedException>(() =>  LogTest(message, ErrorSeverity.FatalError));
        }

        [Test]
        public void InlineWarning()
        {
            string internalMessage = "Message";
            ErrorSeverity severity = ErrorSeverity.Warning;
            Logging.LogNullReferenceError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.Reference, severity));
            Logging.LogEmptyCollectionError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.EmptyCollection, severity));
            Logging.LogPrimitiveHighValueError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.PrimitivesHighValue, severity));
            Logging.LogPrimitiveLowValueError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.PrimitivesLowValue, severity));
            Logging.LogPrimitiveOddValueError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.PrimitivesOddValue, severity));
            Logging.LogSingletonError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.Singleton, severity));
            Logging.LogUnknownError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.UnknownError, severity));
            Logging.LogRegularStringMessage(internalMessage, severity);
            LogAssert.Expect(Logging.StandardStandardMessageFormat(internalMessage, severity));
        }

        private static void LogTest(string internalMessage = "internalMessage", ErrorSeverity severity = ErrorSeverity.None)
        {
            Logging.LogNullReferenceError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.Reference, severity));
            Logging.LogEmptyCollectionError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.EmptyCollection, severity));
            Logging.LogPrimitiveHighValueError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.PrimitivesHighValue, severity));
            Logging.LogPrimitiveLowValueError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.PrimitivesLowValue, severity));
            Logging.LogPrimitiveOddValueError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.PrimitivesOddValue, severity));
            Logging.LogSingletonError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.Singleton, severity));
            Logging.LogUnknownError(internalMessage, severity);
            LogAssert.Expect(Logging.AllErrorSubjectSeverityStrings(internalMessage, ErrorSubject.UnknownError, severity));
            Logging.LogRegularStringMessage(internalMessage, severity);
            LogAssert.Expect(Logging.StandardStandardMessageFormat(internalMessage, severity));
        }
    }
}