// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;

namespace Autofac.Extensions.DependencyInjection.Test;

public class KeyTypeManipulationTests
{
    [Fact]
    public void ChangeToCompatibleType_InvalidTypeConverterAttribute()
    {
        var ex = Assert.Throws<KeyTypeConversionException>(() =>
            KeyTypeManipulation.ChangeToCompatibleType("15", typeof(int), new TypeConverterAttribute(typeof(string))));

        Assert.Equal(typeof(string), ex.ResolutionKeyType);
        Assert.Equal(typeof(int), ex.AttributeKeyType);
        Assert.IsType<InvalidOperationException>(ex.InnerException);
    }

    [Fact]
    public void ChangeToCompatibleType_NullDestinationType()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => KeyTypeManipulation.ChangeToCompatibleType("15", null!));
        Assert.Equal("destinationType", ex.ParamName);
    }

    [Fact]
    public void ChangeToCompatibleType_NullMemberInfo()
    {
        var actual = KeyTypeManipulation.ChangeToCompatibleType("123", typeof(int), (System.Reflection.MemberInfo)null!);
        Assert.Equal(123, actual);
    }

    [Fact]
    public void ChangeToCompatibleType_NullParameterInfo()
    {
        var actual = KeyTypeManipulation.ChangeToCompatibleType("123", typeof(int), (System.Reflection.ParameterInfo)null!);
        Assert.Equal(123, actual);
    }

    [Fact]
    public void ChangeToCompatibleType_NullValueForReferenceType()
    {
        var actual = KeyTypeManipulation.ChangeToCompatibleType(null, typeof(string));
        Assert.Null(actual);
    }

    [Fact]
    public void ChangeToCompatibleType_NullValueForValueType()
    {
        var actual = KeyTypeManipulation.ChangeToCompatibleType(null, typeof(int));
        Assert.Equal(0, actual);
    }

    [Fact]
    public void ChangeToCompatibleType_TryParseReturnsFalse()
    {
        var ex = Assert.Throws<KeyTypeConversionException>(() => KeyTypeManipulation.ChangeToCompatibleType("not-valid", typeof(ParseOnlyType)));
        Assert.Equal(typeof(string), ex.ResolutionKeyType);
        Assert.Equal(typeof(ParseOnlyType), ex.AttributeKeyType);
    }

    [Fact]
    public void ChangeToCompatibleType_TypeConverterCannotConvertFrom()
    {
        var actual = KeyTypeManipulation.ChangeToCompatibleType(
            15,
            typeof(string),
            new TypeConverterAttribute(typeof(NonConvertingConverter)));

        Assert.Equal("15", actual);
    }

    [Fact]
    public void ChangeToCompatibleType_TypeConverterOnParameter()
    {
        var ctor = typeof(HasTypeConverterAttributes).GetConstructor(new Type[] { typeof(Convertible) });
        Assert.NotNull(ctor);
        var member = ctor.GetParameters()[0];
        var actual = KeyTypeManipulation.ChangeToCompatibleType("25", typeof(Convertible), member) as Convertible;
        Assert.NotNull(actual);
        Assert.Equal(25, actual.Value);
    }

    [Fact]
    public void ChangeToCompatibleType_TypeConverterOnProperty()
    {
        var member = typeof(HasTypeConverterAttributes).GetProperty("Property");
        Assert.NotNull(member);
        var actual = KeyTypeManipulation.ChangeToCompatibleType("25", typeof(Convertible), member) as Convertible;
        Assert.NotNull(actual);
        Assert.Equal(25, actual.Value);
    }

    [Fact]
    public void ChangeToCompatibleType_TypeWithTryParse()
    {
        var address = "127.0.0.1";
        var value = KeyTypeManipulation.ChangeToCompatibleType(address, typeof(IPAddress));
        Assert.Equal(value, IPAddress.Parse(address));
    }

    [Fact]
    public void ChangeToCompatibleType_ValueAlreadyCompatible()
    {
        var actual = KeyTypeManipulation.ChangeToCompatibleType(15, typeof(int));
        Assert.Equal(15, actual);
    }

    [Theory]
    [MemberData(nameof(ParsingCultures))]
    public void ChangeToCompatibleType_VariousCurrentCultures(CultureInfo culture)
    {
        TestCulture.With(
            culture,
            () =>
            {
                var actual = KeyTypeManipulation.ChangeToCompatibleType("123.456", typeof(double));
                Assert.Equal(123.456, actual);
            });
    }

    public static IEnumerable<object[]> ParsingCultures()
    {
        yield return new object[] { new CultureInfo("en-US") };
        yield return new object[] { new CultureInfo("es-MX") };
        yield return new object[] { new CultureInfo("it-IT") };
        yield return new object[] { CultureInfo.InvariantCulture };
    }

    [SuppressMessage("CA1812", "CA1812", Justification = "Class instantiated through reflection.")]
    private class Convertible
    {
        public int Value
        {
            get; set;
        }
    }

    [SuppressMessage("CA1812", "CA1812", Justification = "Class instantiated through reflection.")]
    private class ConvertibleConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is not string str)
            {
                return base.ConvertFrom(context, culture, value);
            }

            var converter = TypeDescriptor.GetConverter(typeof(int));
            return new Convertible { Value = (int)converter.ConvertFromString(context, culture, str)! };
        }
    }

    [SuppressMessage("CA1812", "CA1812", Justification = "Class instantiated through reflection.")]
    private class NonConvertingConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        {
            return false;
        }
    }

    [SuppressMessage("CA1812", "CA1812", Justification = "Class instantiated through reflection.")]
    private class HasTypeConverterAttributes
    {
        public HasTypeConverterAttributes([TypeConverter(typeof(ConvertibleConverter))] Convertible parameter)
        {
            Property = parameter;
        }

        [TypeConverter(typeof(ConvertibleConverter))]
        public Convertible Property
        {
            get; set;
        }
    }

    private readonly struct ParseOnlyType
    {
        public static bool TryParse(string value, out ParseOnlyType parsed)
        {
            parsed = default;
            return false;
        }
    }
}
