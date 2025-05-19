using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup; // For MarkupExtension

namespace BlockListerPlugin.UI
{
    /// <summary>
    /// Converts an enumeration value to a boolean value if it matches the parameter.
    /// Used for binding RadioButtons to an enum property.
    /// </summary>
    public class EnumToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter == null) return false; // No se puede comparar con un parámetro nulo en este contexto
            
            string? parameterString = parameter as string;
            if (string.IsNullOrEmpty(parameterString)) return false;

            if (value == null) return false; // El valor del enum no es nulo, pero el parámetro sí lo era (o no era string)

            // Intentar parsear el parámetro string al tipo del enum 'value'
            try
            {
                object parameterEnumValue = Enum.Parse(value.GetType(), parameterString, true);
                return value.Equals(parameterEnumValue);
            }
            catch
            {
                // Si el parámetro no es un miembro válido del enum, no coinciden
                return false;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !(bool)value || parameter == null)
            {
                return DependencyProperty.UnsetValue;
            }

            string? parameterString = parameter as string;
            if (string.IsNullOrEmpty(parameterString))
            {
                return DependencyProperty.UnsetValue;
            }
            
            Type enumType = targetType;
            // Si el targetType es nullable (ej. ListSortDirection?), obtenemos el tipo subyacente.
            if (Nullable.GetUnderlyingType(targetType) != null)
            {
                enumType = Nullable.GetUnderlyingType(targetType);
            }
            
            if (enumType == null) return DependencyProperty.UnsetValue;

            try
            {
                return Enum.Parse(enumType, parameterString, true);
            }
            catch (ArgumentException)
            {
                return DependencyProperty.UnsetValue;
            }
        }
    }

    public class NullableEnumToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string? parameterString = parameter as string;

            if (string.Equals(parameterString, "null", StringComparison.OrdinalIgnoreCase))
            {
                return value == null;
            }

            if (value == null || parameterString == null) // Si el valor es nulo y el parámetro no es "null", no coinciden
            {
                return false;
            }
            
            // Intentar parsear el parámetro string al tipo del enum 'value'
            try
            {
                object parameterEnumValue = Enum.Parse(value.GetType(), parameterString, true);
                return value.Equals(parameterEnumValue);
            }
            catch
            {
                return false;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !(bool)value)
            {
                return DependencyProperty.UnsetValue;
            }

            string? parameterString = parameter as string;

            if (string.Equals(parameterString, "null", StringComparison.OrdinalIgnoreCase))
            {
                return null; // Establecer la propiedad del ViewModel a null.
            }
            
            if (string.IsNullOrEmpty(parameterString))
            {
                 return DependencyProperty.UnsetValue;
            }

            Type enumType = targetType;
            if (Nullable.GetUnderlyingType(targetType) != null)
            {
                enumType = Nullable.GetUnderlyingType(targetType);
            }

            if (enumType == null) return DependencyProperty.UnsetValue;

            try
            {
                return Enum.Parse(enumType, parameterString, true);
            }
            catch (ArgumentException)
            {
                return DependencyProperty.UnsetValue;
            }
        }
    }


    public class EnumToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return Visibility.Collapsed;

            string enumValue = value.ToString();
            string targetValue = parameter.ToString();

            return enumValue.Equals(targetValue, StringComparison.InvariantCultureIgnoreCase) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); // No se necesita para este caso de uso
        }
    }

    public class EnumBindingSourceExtension : MarkupExtension
    {
        private Type _enumType;
        public Type EnumType
        {
            get { return _enumType; }
            set
            {
                if (value != _enumType)
                {
                    if (null != value)
                    {
                        Type enumType = Nullable.GetUnderlyingType(value) ?? value;
                        if (!enumType.IsEnum)
                            throw new ArgumentException("Type must be an Enum.");
                    }
                    _enumType = value;
                }
            }
        }

        public EnumBindingSourceExtension() { }

        public EnumBindingSourceExtension(Type enumType)
        {
            this.EnumType = enumType;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (null == _enumType)
                throw new InvalidOperationException("The EnumType must be specified.");

            Type actualEnumType = Nullable.GetUnderlyingType(_enumType) ?? _enumType;
            Array enumValues = Enum.GetValues(actualEnumType);

            // Crear una lista de objetos anónimos o una clase simple para mostrar descripciones
            var items = new System.Collections.Generic.List<object>();
            foreach (var enumValue in enumValues)
            {
                items.Add(new
                {
                    Value = enumValue,
                    Description = GetDescription(enumValue)
                });
            }
            return items;
        }

        private string GetDescription(object enumValue)
        {
            var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());
            var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : enumValue.ToString();
        }
    }
}